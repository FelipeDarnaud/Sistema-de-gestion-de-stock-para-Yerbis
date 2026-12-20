<%@ Page Language="C#" MasterPageFile="~/Paginas/SiteMaster.master" Culture="es-AR" %>
<%@ Import Namespace="GestionDeStock" %>
<%@ Import Namespace="negocio.Servicios.Seguridad" %>
<%@ Import Namespace="dominio.Entidades.Seguridad" %>
<%@ Assembly Name="System.Transactions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" %>
<%@ Import Namespace="System.Transactions" %>
<script runat="server">
    // Se conservan como origen de la migracion de permisos, fuera del editor.
    private static readonly HashSet<string> PermisosReemplazados = new HashSet<string>
    {
        "AGREGAR_CATALOGO_STOCK",
        "EDITAR_CATALOGO_STOCK",
        "ACTIVAR_DESACTIVAR_STOCK",
        "AJUSTAR_INVENTARIO_STOCK"
    };

    private readonly RolService roles = new RolService();
    private readonly RolPermisoService permisos = new RolPermisoService();

    protected void Page_Init(object sender, EventArgs e)
    {
        if (Session["ClaveFormularios"] == null)
            Session["ClaveFormularios"] = Guid.NewGuid().ToString("N");
        ViewStateUserKey = (string)Session["ClaveFormularios"];
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack) Ejecutar(Cargar);
    }

    private void Cargar()
    {
        gvGrupos.DataSource = roles.Listar().Where(r => r.Nombre != "Sistema").Select(r => new
        {
            r.IdRol, r.Nombre, r.Descripcion,
            Estado = r.Activo ? "Activo" : "Inactivo",
            Editable = r.Activo && !EsProtegido(r),
            Reactivable = !r.Activo && !EsProtegido(r),
            Permisos = r.Nombre == SeguridadWeb.Admin ? "Acceso completo" :
                string.Join(", ", permisos.ListarPermisosPorRol(r.IdRol).Where(p => !PermisosReemplazados.Contains(p.Nombre)).Select(p => p.Descripcion ?? p.Nombre))
        }).ToList();
        gvGrupos.DataBind();
    }

    private static bool EsProtegido(Rol rol)
    {
        return string.Equals(rol.Nombre, SeguridadWeb.Admin, StringComparison.OrdinalIgnoreCase)
            || string.Equals(rol.Nombre, "Sistema", StringComparison.OrdinalIgnoreCase);
    }

    private CheckBoxList ListaDeModulo(string permiso)
    {
        switch (permiso)
        {
            case "STOCK":
            case "REGISTRAR_INGRESOS_STOCK":
            case "AGREGAR_PRODUCTOS_STOCK":
            case "AGREGAR_PROVEEDORES_STOCK":
            case "EDITAR_PRODUCTOS_STOCK":
            case "EDITAR_PROVEEDORES_STOCK":
            case "ACTIVAR_PRODUCTOS_STOCK":
            case "ACTIVAR_PROVEEDORES_STOCK":
            case "DESACTIVAR_PRODUCTOS_STOCK":
            case "DESACTIVAR_PROVEEDORES_STOCK":
            case "SUMAR_INVENTARIO_STOCK":
            case "DESCONTAR_INVENTARIO_STOCK":
            case "CONFIRMAR_INGRESOS_PENDIENTES_STOCK":
                return listaStock;
            case "VENTAS":
            case "REGISTRAR_VENTAS":
            case "AGREGAR_CLIENTES_VENTAS":
            case "EXPORTAR_HISTORIAL_VENTAS":
                return listaVentas;
            default:
                return listaOtros;
        }
    }

    private void Abrir(Rol rol)
    {
        ViewState["GrupoId"] = rol?.IdRol ?? 0;
        nombre.Text = rol?.Nombre ?? "";
        descripcion.Text = rol?.Descripcion ?? "";
        var catalogo = new PermisoService().Listar().Where(p => !PermisosReemplazados.Contains(p.Nombre));
        var actuales = new HashSet<int>(rol == null ? Enumerable.Empty<int>() :
            permisos.ListarPermisosPorRol(rol.IdRol).Select(p => p.IdPermiso));
        listaStock.Items.Clear();
        listaVentas.Items.Clear();
        listaOtros.Items.Clear();
        foreach (var permiso in catalogo.OrderBy(p => p.Nombre == "STOCK" || p.Nombre == "VENTAS" ? 0 : 1)
            .ThenBy(p => p.Descripcion))
        {
            var item = new ListItem(permiso.Descripcion ?? permiso.Nombre, permiso.IdPermiso.ToString());
            item.Selected = actuales.Contains(permiso.IdPermiso);
            ListaDeModulo(permiso.Nombre).Items.Add(item);
        }
        otros.Visible = listaOtros.Items.Count > 0;
        editor.Visible = true;
    }

    protected void Nuevo_Click(object sender, EventArgs e) { Ejecutar(() => Abrir(null)); }
    protected void Cancelar_Click(object sender, EventArgs e) { editor.Visible = false; }

    protected void Grupos_Command(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName != "EditarGrupo" && e.CommandName != "BajaGrupo" && e.CommandName != "ActivarGrupo") return;
        Ejecutar(() =>
        {
            var rol = roles.ObtenerPorId(Convert.ToInt32(e.CommandArgument));
            if (rol == null || EsProtegido(rol))
                throw new InvalidOperationException("Ese grupo no se puede modificar.");

            if (e.CommandName == "EditarGrupo")
            {
                if (!rol.Activo) throw new InvalidOperationException("Activá el grupo antes de editarlo.");
                Abrir(rol);
                return;
            }

            if (e.CommandName == "ActivarGrupo")
            {
                roles.Activar(rol.IdRol);
                mensaje.Text = "Grupo activado. Sus permisos vuelven a aplicarse a los usuarios asignados.";
            }
            else
            {
                roles.Desactivar(rol.IdRol);
                mensaje.Text = "Grupo desactivado. Sus permisos dejaron de aplicarse.";
            }

            editor.Visible = false;
            Cargar();
        });
    }

    protected void Guardar_Click(object sender, EventArgs e)
    {
        Ejecutar(() =>
        {
            int id = (int)(ViewState["GrupoId"] ?? 0);
            var elegido = new Rol { Nombre = nombre.Text.Trim(), Descripcion = descripcion.Text, Activo = true };
            if (EsProtegido(elegido)) throw new ArgumentException("Ese nombre está reservado.");
            var seleccion = listaStock.Items.Cast<ListItem>().Concat(listaVentas.Items.Cast<ListItem>())
                .Concat(listaOtros.Items.Cast<ListItem>()).Where(i => i.Selected)
                .Select(i => int.Parse(i.Value)).ToList();
            using (var transaccion = new TransactionScope())
            {
                if (id == 0) id = roles.Agregar(elegido);
                else
                {
                    var anterior = roles.ObtenerPorId(id);
                    if (anterior == null || !anterior.Activo || EsProtegido(anterior))
                        throw new InvalidOperationException("Ese grupo no se puede modificar.");
                    elegido.IdRol = id;
                    roles.Modificar(elegido);
                }
                var actuales = permisos.ListarPermisosPorRol(id).Where(p => !PermisosReemplazados.Contains(p.Nombre))
                    .Select(p => p.IdPermiso).ToList();
                foreach (int permiso in actuales.Except(seleccion)) permisos.Quitar(id, permiso);
                foreach (int permiso in seleccion.Except(actuales)) permisos.Asignar(id, permiso);
                transaccion.Complete();
            }
            editor.Visible = false;
            Cargar();
            mensaje.Text = "Grupo guardado.";
        });
    }

    private void Ejecutar(Action accion)
    {
        mensaje.Text = "";
        try { accion(); }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.TraceError("Administración de grupos: {0}", ex);
            mensaje.Text = ex is ArgumentException || ex is InvalidOperationException ? ex.Message : "No se pudo completar la operación.";
        }
    }
</script>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <h1 class="h3 fw-bold mb-3">Administrar grupos</h1>
    <p role="status"><asp:Literal ID="mensaje" runat="server" Mode="Encode" /></p>
    <div class="card border-0 shadow-sm mb-4"><div class="card-body">
        <asp:Button runat="server" Text="Nuevo grupo" CssClass="btn btn-success mb-3" OnClick="Nuevo_Click" />
        <div class="table-responsive">
            <asp:GridView ID="gvGrupos" runat="server" AutoGenerateColumns="false" CssClass="table table-hover align-middle"
                GridLines="None" OnRowCommand="Grupos_Command" EmptyDataText="No hay grupos.">
                <Columns>
                    <asp:BoundField DataField="Nombre" HeaderText="Grupo" />
                    <asp:BoundField DataField="Descripcion" HeaderText="Descripción" />
                    <asp:BoundField DataField="Permisos" HeaderText="Permisos" />
                    <asp:BoundField DataField="Estado" HeaderText="Estado" />
                    <asp:TemplateField HeaderText="Acciones"><ItemTemplate>
                        <asp:LinkButton runat="server" Text="Editar" CssClass="btn btn-sm btn-outline-secondary" CommandName="EditarGrupo"
                            CommandArgument='<%# Eval("IdRol") %>' Visible='<%# (bool)Eval("Editable") %>' />
                        <asp:LinkButton runat="server" Text="Dar de baja" CssClass="btn btn-sm btn-outline-danger" CommandName="BajaGrupo"
                            CommandArgument='<%# Eval("IdRol") %>' Visible='<%# (bool)Eval("Editable") %>'
                            OnClientClick="return confirm('¿Dar de baja el grupo? Sus permisos dejarán de aplicarse a sus usuarios.');" />
                        <asp:LinkButton runat="server" Text="Activar" CssClass="btn btn-sm btn-outline-success" CommandName="ActivarGrupo"
                            CommandArgument='<%# Eval("IdRol") %>' Visible='<%# (bool)Eval("Reactivable") %>'
                            OnClientClick="return confirm('¿Activar el grupo? Sus permisos volverán a aplicarse a sus usuarios.');" />
                    </ItemTemplate></asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </div></div>
    <asp:Panel ID="editor" runat="server" Visible="false" CssClass="card border-0 shadow-sm" DefaultButton="guardar">
        <div class="card-body">
            <asp:Label runat="server" AssociatedControlID="nombre" Text="Nombre del grupo" CssClass="form-label" />
            <asp:TextBox ID="nombre" runat="server" CssClass="form-control mb-3" MaxLength="80" />
            <asp:Label runat="server" AssociatedControlID="descripcion" Text="Descripción" CssClass="form-label" />
            <asp:TextBox ID="descripcion" runat="server" CssClass="form-control mb-3" MaxLength="250" />
            <p class="text-muted mb-3">El acceso a cada módulo habilita la consulta. Marcá las acciones que el grupo puede realizar dentro del módulo.</p>
            <div class="row g-3 mb-3">
                <div class="col-12 col-lg-6">
                    <fieldset class="border rounded p-3 h-100">
                        <legend class="h6 float-none w-auto px-1">Stock</legend>
                        <asp:CheckBoxList ID="listaStock" runat="server" RepeatLayout="UnorderedList" CssClass="list-unstyled mb-0" />
                    </fieldset>
                </div>
                <div class="col-12 col-lg-6">
                    <fieldset class="border rounded p-3 h-100">
                        <legend class="h6 float-none w-auto px-1">Ventas</legend>
                        <asp:CheckBoxList ID="listaVentas" runat="server" RepeatLayout="UnorderedList" CssClass="list-unstyled mb-0" />
                    </fieldset>
                </div>
            </div>
            <asp:PlaceHolder ID="otros" runat="server">
                <fieldset class="border rounded p-3 mb-3">
                    <legend class="h6 float-none w-auto px-1">Otros permisos</legend>
                    <asp:CheckBoxList ID="listaOtros" runat="server" RepeatLayout="UnorderedList" CssClass="list-unstyled mb-0" />
                </fieldset>
            </asp:PlaceHolder>
            <asp:Button ID="guardar" runat="server" Text="Guardar grupo" CssClass="btn btn-success" OnClick="Guardar_Click" />
            <asp:Button runat="server" Text="Cancelar" CssClass="btn btn-outline-secondary" OnClick="Cancelar_Click" />
        </div>
    </asp:Panel>
</asp:Content>
