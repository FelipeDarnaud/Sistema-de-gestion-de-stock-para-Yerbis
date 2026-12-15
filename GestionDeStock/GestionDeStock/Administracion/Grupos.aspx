<%@ Page Language="C#" MasterPageFile="~/Paginas/SiteMaster.master" Culture="es-AR" %>
<%@ Import Namespace="GestionDeStock" %>
<%@ Import Namespace="negocio.Servicios.Seguridad" %>
<%@ Import Namespace="dominio.Entidades.Seguridad" %>
<%@ Assembly Name="System.Transactions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" %>
<%@ Import Namespace="System.Transactions" %>
<script runat="server">
    private readonly RolService roles = new RolService();
    private readonly RolPermisoService permisos = new RolPermisoService();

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
            Permisos = r.Nombre == SeguridadWeb.Admin ? "Acceso completo" :
                string.Join(", ", permisos.ListarPermisosPorRol(r.IdRol).Select(p => p.Descripcion ?? p.Nombre))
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
        listaPermisos.DataSource = new PermisoService().Listar();
        listaPermisos.DataTextField = "Descripcion";
        listaPermisos.DataValueField = "IdPermiso";
        listaPermisos.DataBind();
        if (rol != null)
        {
            var actuales = permisos.ListarPermisosPorRol(rol.IdRol).Select(p => p.IdPermiso).ToList();
            foreach (ListItem item in listaPermisos.Items) item.Selected = actuales.Contains(int.Parse(item.Value));
        }
        editor.Visible = true;
    }

    protected void Nuevo_Click(object sender, EventArgs e) { Ejecutar(() => Abrir(null)); }
    protected void Cancelar_Click(object sender, EventArgs e) { editor.Visible = false; }

    protected void Grupos_Command(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName != "EditarGrupo" && e.CommandName != "BajaGrupo") return;
        Ejecutar(() =>
        {
            var rol = roles.ObtenerPorId(Convert.ToInt32(e.CommandArgument));
            if (rol == null || !rol.Activo || EsProtegido(rol))
                throw new InvalidOperationException("Ese grupo no se puede modificar.");
            if (e.CommandName == "EditarGrupo") Abrir(rol);
            else
            {
                roles.Desactivar(rol.IdRol);
                editor.Visible = false;
                Cargar();
                mensaje.Text = "Grupo desactivado. Sus permisos dejaron de aplicarse.";
            }
        });
    }

    protected void Guardar_Click(object sender, EventArgs e)
    {
        Ejecutar(() =>
        {
            int id = (int)(ViewState["GrupoId"] ?? 0);
            var elegido = new Rol { Nombre = nombre.Text.Trim(), Descripcion = descripcion.Text, Activo = true };
            if (EsProtegido(elegido)) throw new ArgumentException("Ese nombre está reservado.");
            var seleccion = listaPermisos.Items.Cast<ListItem>().Where(i => i.Selected)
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
                var actuales = permisos.ListarPermisosPorRol(id).Select(p => p.IdPermiso).ToList();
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
            <fieldset><legend class="h6">Permisos del grupo</legend>
                <asp:CheckBoxList ID="listaPermisos" runat="server" RepeatLayout="UnorderedList" CssClass="list-unstyled" />
            </fieldset>
            <asp:Button ID="guardar" runat="server" Text="Guardar grupo" CssClass="btn btn-success" OnClick="Guardar_Click" />
            <asp:Button runat="server" Text="Cancelar" CssClass="btn btn-outline-secondary" OnClick="Cancelar_Click" />
        </div>
    </asp:Panel>
</asp:Content>
