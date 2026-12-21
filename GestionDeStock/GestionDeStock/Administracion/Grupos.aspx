<%@ Page Language="C#" MasterPageFile="~/Paginas/SiteMaster.master" Culture="es-AR" %>
<%@ Import Namespace="GestionDeStock" %>
<%@ Import Namespace="negocio.Servicios.Seguridad" %>
<%@ Import Namespace="dominio.Entidades.Seguridad" %>
<%@ Assembly Name="System.Transactions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" %>
<%@ Import Namespace="System.Transactions" %>
<script runat="server">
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
        var catalogo = new PermisoService().Listar();
        gvGrupos.DataSource = roles.Listar().Where(r => r.Nombre != "Sistema").Select(r => new
        {
            r.IdRol, r.Nombre, r.Descripcion,
            Estado = r.Activo ? "Activo" : "Inactivo",
            Editable = r.Activo && !EsProtegido(r),
            Reactivable = !r.Activo && !EsProtegido(r),
            Permisos = r.Nombre == SeguridadWeb.Admin ? "<span class=\"permisos-chip permisos-chip--completo\">Acceso completo</span>" :
                CatalogoPermisosWeb.Resumen(catalogo, permisos.ListarPermisosPorRol(r.IdRol))
        }).ToList();
        gvGrupos.DataBind();
    }

    private static bool EsProtegido(Rol rol)
    {
        return string.Equals(rol.Nombre, SeguridadWeb.Admin, StringComparison.OrdinalIgnoreCase)
            || string.Equals(rol.Nombre, "Sistema", StringComparison.OrdinalIgnoreCase);
    }

    private void Abrir(Rol rol)
    {
        ViewState["GrupoId"] = rol?.IdRol ?? 0;
        nombre.Text = rol?.Nombre ?? "";
        descripcion.Text = rol?.Descripcion ?? "";
        var catalogo = new PermisoService().Listar();
        var actuales = new HashSet<int>(rol == null ? Enumerable.Empty<int>() :
            permisos.ListarPermisosPorRol(rol.IdRol).Select(p => p.IdPermiso));
        arbolPermisos.Text = CatalogoPermisosWeb.Arbol(catalogo, actuales);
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
            if (!editor.Visible || !(ViewState["GrupoId"] is int id))
                throw new InvalidOperationException("Volvé a abrir el editor del grupo.");
            var elegido = new Rol { Nombre = nombre.Text.Trim(), Descripcion = descripcion.Text, Activo = true };
            var catalogo = new PermisoService().Listar().Where(CatalogoPermisosWeb.Editable).ToList();
            var habilitados = new HashSet<int>(catalogo.Select(p => p.IdPermiso));
            var seleccion = new HashSet<int>();
            foreach (string valor in Request.Form.GetValues("permisoGrupo") ?? new string[0])
            {
                if (!int.TryParse(valor, out int permiso) || !habilitados.Contains(permiso))
                    throw new ArgumentException("La selección contiene un permiso que ya no está disponible.");
                seleccion.Add(permiso);
            }
            arbolPermisos.Text = CatalogoPermisosWeb.Arbol(catalogo, seleccion);
            if (EsProtegido(elegido)) throw new ArgumentException("Ese nombre está reservado.");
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
                var actuales = permisos.ListarPermisosPorRol(id).Where(CatalogoPermisosWeb.Editable)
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
                    <asp:TemplateField HeaderText="Accesos"><ItemTemplate><%# Eval("Permisos") %></ItemTemplate></asp:TemplateField>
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
            <h2 class="h5 mt-4">Permisos del grupo</h2>
            <p class="text-secondary">Abrí un módulo para elegir pantallas y acciones, o marcá todos los permisos de una rama.</p>
            <asp:Literal ID="arbolPermisos" runat="server" />
            <div class="mt-3">
            <asp:Button ID="guardar" runat="server" Text="Guardar grupo" CssClass="btn btn-success" OnClick="Guardar_Click" />
            <asp:Button runat="server" Text="Cancelar" CssClass="btn btn-outline-secondary" OnClick="Cancelar_Click" />
            </div>
        </div>
    </asp:Panel>
<script src="<%= ((GestionDeStock.SiteMaster)Master).RecursoVersionado("~/Scripts/PermisosGrupos.js") %>"></script>
</asp:Content>
