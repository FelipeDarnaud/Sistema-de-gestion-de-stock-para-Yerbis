<%@ Page Language="C#" MasterPageFile="~/Paginas/SiteMaster.master" Culture="es-AR" %>
<%@ Import Namespace="GestionDeStock" %>
<%@ Import Namespace="negocio.Servicios.Seguridad" %>
<%@ Import Namespace="dominio.Entidades.Seguridad" %>
<%@ Assembly Name="System.Transactions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" %>
<%@ Import Namespace="System.Transactions" %>
<script runat="server">
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack) Ejecutar(() =>
        {
            CargarRoles();
            CargarUsuarios();
        });
    }

    private void CargarRoles()
    {
        var roles = new RolService().Listar().Where(r => r.Activo).ToList();
        ddlRol.DataSource = roles;
        ddlRol.DataTextField = "Nombre"; ddlRol.DataValueField = "IdRol"; ddlRol.DataBind();
    }

    private void CargarUsuarios()
    {
        string filtro = txtBuscar.Text.Trim();
        var grupos = new GrupoUsuarioService();
        gvUsuarios.DataSource = new UsuarioService().Listar().Where(u =>
            (u.Nombre + " " + u.Apellido + " " + u.NombreUsuario + " " + u.Email)
                .IndexOf(filtro, StringComparison.CurrentCultureIgnoreCase) >= 0)
            .OrderBy(u => u.NombreUsuario).Select(u => new
            {
                u.IdUsuario, u.NombreUsuario, Nombre = u.Nombre + " " + u.Apellido,
                Rol = string.Join(", ", grupos.ListarGrupos(u.IdUsuario).Where(g => g.Activo).Select(g => g.Nombre)),
                Estado = u.Activo ? "Activo" : "Inactivo",
                Editable = u.Activo && u.IdUsuario != SeguridadWeb.UsuarioActual.IdUsuario
            }).ToList();
        gvUsuarios.DataBind();
    }

    protected void Buscar_Click(object sender, EventArgs e)
    {
        Ejecutar(() => { gvUsuarios.PageIndex = 0; CargarUsuarios(); });
    }

    protected void Paginar(object sender, GridViewPageEventArgs e)
    {
        Ejecutar(() => { gvUsuarios.PageIndex = e.NewPageIndex; CargarUsuarios(); });
    }

    protected void Nuevo_Click(object sender, EventArgs e)
    {
        ViewState.Remove("UsuarioEditado");
        tituloEdicion.Text = "Nuevo usuario";
        txtNombre.Text = txtApellido.Text = txtUsuario.Text = txtEmail.Text = "";
        ddlRol.ClearSelection();
        phAlta.Visible = pnlEdicion.Visible = true;
    }

    protected void Usuarios_Command(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName != "EditarUsuario" && e.CommandName != "DesactivarUsuario" && e.CommandName != "ResetearClave") return;
        Ejecutar(() =>
        {
            int id = Convert.ToInt32(e.CommandArgument);
            if (id == SeguridadWeb.UsuarioActual.IdUsuario)
                throw new InvalidOperationException("El rol de tu propia cuenta no se puede cambiar desde esta pantalla.");
            var servicio = new UsuarioService();
            var usuario = servicio.ObtenerPorId(id);
            if (usuario == null || !usuario.Activo)
                throw new InvalidOperationException("El usuario no está activo.");
            if (e.CommandName == "ResetearClave")
            {
                if (!Request.IsSecureConnection && !Request.IsLocal)
                    throw new InvalidOperationException("Usá HTTPS para entregar una clave temporal.");
                string clave = SeguridadWeb.CrearClaveTemporal(out string hash);
                servicio.CambiarPasswordHash(id, hash, SeguridadWeb.UsuarioActual.IdUsuario);
                Avisar("Clave temporal para " + usuario.NombreUsuario + ": " + clave
                    + ". Entregásela en privado. Vence en 24 horas.", true);
                return;
            }
            if (e.CommandName == "DesactivarUsuario")
            {
                servicio.Desactivar(id, SeguridadWeb.UsuarioActual.IdUsuario);
                pnlEdicion.Visible = false;
                CargarUsuarios();
                Avisar("Usuario desactivado.", true);
                return;
            }

            ViewState["UsuarioEditado"] = id;
            tituloEdicion.Text = "Editar usuario " + usuario.NombreUsuario;
            txtNombre.Text = usuario.Nombre;
            txtApellido.Text = usuario.Apellido;
            txtUsuario.Text = usuario.NombreUsuario;
            txtEmail.Text = usuario.Email;
            var asignados = new GrupoUsuarioService().ListarGrupos(id).Select(g => g.IdRol).ToList();
            foreach (ListItem item in ddlRol.Items)
                item.Selected = asignados.Contains(int.Parse(item.Value));
            phAlta.Visible = false;
            pnlEdicion.Visible = true;
        });
    }

    protected void Guardar_Click(object sender, EventArgs e)
    {
        Ejecutar(() =>
        {
            var seleccion = ddlRol.Items.Cast<ListItem>().Where(i => i.Selected)
                .Select(i => int.Parse(i.Value)).ToList();
            if (!SeguridadWeb.EsAdmin || seleccion.Count == 0)
                throw new ArgumentException("Seleccioná al menos un grupo activo.");

            var servicio = new UsuarioService();
            int responsable = SeguridadWeb.UsuarioActual.IdUsuario;
            using (var transaccion = new TransactionScope())
            {
                int id;
                if (ViewState["UsuarioEditado"] is int editado)
                {
                    id = editado;
                    if (id == responsable) throw new InvalidOperationException("No podés cambiar tu propia cuenta desde esta pantalla.");
                    var usuario = servicio.ObtenerPorId(id);
                    if (usuario == null || !usuario.Activo) throw new InvalidOperationException("El usuario no está activo.");
                    usuario.IdRol = seleccion.Contains(usuario.IdRol) ? usuario.IdRol : seleccion[0];
                    usuario.Nombre = txtNombre.Text;
                    usuario.Apellido = txtApellido.Text;
                    usuario.NombreUsuario = txtUsuario.Text;
                    usuario.Email = txtEmail.Text;
                    servicio.Modificar(usuario, responsable);
                }
                else
                {
                    if (!Request.IsSecureConnection && !Request.IsLocal)
                        throw new InvalidOperationException("Usá HTTPS para crear credenciales.");
                    string hash = SeguridadWeb.GenerarHash(txtPassword.Text);
                    id = servicio.Agregar(new Usuario(seleccion[0], txtNombre.Text, txtApellido.Text,
                        txtEmail.Text, txtUsuario.Text, hash), responsable);
                }
                new GrupoUsuarioService().AsignarGrupos(id, seleccion);
                transaccion.Complete();
            }

            pnlEdicion.Visible = false;
            ViewState.Remove("UsuarioEditado");
            gvUsuarios.PageIndex = 0;
            CargarUsuarios();
            Avisar("Usuario guardado.", true);
        });
    }

    protected void Cancelar_Click(object sender, EventArgs e)
    {
        ViewState.Remove("UsuarioEditado"); pnlEdicion.Visible = false;
    }

    private void Ejecutar(Action accion)
    {
        pnlMensaje.Visible = false;
        try { accion(); }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.TraceError("Administración de usuarios: {0}", ex);
            Avisar(ex is ArgumentException || ex is InvalidOperationException ? ex.Message
                : "No se pudo completar la operación. Revisá que el usuario no esté repetido.", false);
        }
    }

    private void Avisar(string mensaje, bool correcto)
    {
        pnlMensaje.Visible = true;
        pnlMensaje.CssClass = correcto ? "alert alert-success" : "alert alert-warning";
        litMensaje.Text = mensaje;
    }
</script>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <h1 class="h3 fw-bold mb-3">Administrar usuarios</h1>
    <asp:Panel ID="pnlMensaje" runat="server" EnableViewState="false" Visible="false" role="alert">
        <asp:Literal ID="litMensaje" runat="server" EnableViewState="false" Mode="Encode" />
    </asp:Panel>
    <div class="card border-0 shadow-sm mb-4"><div class="card-body">
        <h2 class="h5 mb-3">Listado de usuarios</h2>
        <asp:Panel runat="server" DefaultButton="btnBuscar" data-filtro-automatico="true" CssClass="lista-herramientas">
            <div class="lista-campo">
                <asp:Label runat="server" AssociatedControlID="txtBuscar" Text="Nombre, usuario o correo" CssClass="form-label" />
                <asp:TextBox ID="txtBuscar" runat="server" MaxLength="150" CssClass="form-control form-control-sm" />
            </div>
            <div class="lista-acciones">
                <asp:Button ID="btnBuscar" runat="server" data-aplicar-filtro="true" Text="Buscar" CssClass="btn btn-sm btn-outline-secondary" OnClick="Buscar_Click" />
                <asp:Button runat="server" Text="Nuevo usuario" CssClass="btn btn-sm btn-success" OnClick="Nuevo_Click" />
            </div>
        </asp:Panel>
        <div class="table-responsive">
            <asp:GridView ID="gvUsuarios" runat="server" CssClass="table table-hover align-middle" GridLines="None"
                AutoGenerateColumns="false" EmptyDataText="No se encontraron usuarios." AllowPaging="true" PageSize="15"
                OnPageIndexChanging="Paginar" OnRowCommand="Usuarios_Command">
                <Columns>
                    <asp:BoundField DataField="NombreUsuario" HeaderText="Usuario" />
                    <asp:BoundField DataField="Nombre" HeaderText="Nombre" />
                    <asp:BoundField DataField="Rol" HeaderText="Grupos" />
                    <asp:BoundField DataField="Estado" HeaderText="Estado" />
                    <asp:TemplateField HeaderText="Acción"><ItemTemplate>
                        <asp:LinkButton runat="server" Text="Editar" CssClass="btn btn-sm btn-outline-secondary"
                            Visible='<%# (bool)Eval("Editable") %>' CommandName="EditarUsuario"
                            CommandArgument='<%# Eval("IdUsuario") %>' />
                        <asp:LinkButton runat="server" Text="Desactivar" CssClass="btn btn-sm btn-outline-danger"
                            Visible='<%# (bool)Eval("Editable") %>' CommandName="DesactivarUsuario"
                            CommandArgument='<%# Eval("IdUsuario") %>'
                            OnClientClick="return confirm('¿Desactivar este usuario?');" />
                        <asp:LinkButton runat="server" Text="Resetear clave" CssClass="btn btn-sm btn-outline-secondary"
                            Visible='<%# (bool)Eval("Editable") %>' CommandName="ResetearClave"
                            CommandArgument='<%# Eval("IdUsuario") %>'
                            OnClientClick="return confirm('¿Generar una clave temporal? La anterior dejará de funcionar.');" />
                    </ItemTemplate></asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </div></div>
    <asp:Panel ID="pnlEdicion" runat="server" Visible="false" CssClass="card border-0 shadow-sm" DefaultButton="btnGuardar">
        <div class="card-body">
            <h2 class="h5"><asp:Literal ID="tituloEdicion" runat="server" Mode="Encode" /></h2>
            <div class="row g-3">
                    <div class="col-md-6"><asp:Label runat="server" AssociatedControlID="txtNombre" Text="Nombre" CssClass="form-label" />
                        <asp:TextBox ID="txtNombre" runat="server" MaxLength="100" CssClass="form-control" /></div>
                    <div class="col-md-6"><asp:Label runat="server" AssociatedControlID="txtApellido" Text="Apellido" CssClass="form-label" />
                        <asp:TextBox ID="txtApellido" runat="server" MaxLength="100" CssClass="form-control" /></div>
                    <div class="col-md-6"><asp:Label runat="server" AssociatedControlID="txtUsuario" Text="Usuario" CssClass="form-label" />
                        <asp:TextBox ID="txtUsuario" runat="server" MaxLength="60" CssClass="form-control" /></div>
                    <div class="col-md-6"><asp:Label runat="server" AssociatedControlID="txtEmail" Text="Correo electrónico" CssClass="form-label" />
                        <asp:TextBox ID="txtEmail" runat="server" MaxLength="254" CssClass="form-control" /></div>
                <asp:PlaceHolder ID="phAlta" runat="server">
                    <div class="col-md-6"><asp:Label runat="server" AssociatedControlID="txtPassword" Text="Contraseña (mínimo 12 caracteres)" CssClass="form-label" />
                        <asp:TextBox ID="txtPassword" runat="server" MaxLength="128" TextMode="Password" autocomplete="new-password" CssClass="form-control" /></div>
                </asp:PlaceHolder>
                <div class="col-md-6"><span class="form-label fw-semibold d-block">Grupos del usuario</span>
                    <asp:CheckBoxList ID="ddlRol" runat="server" RepeatLayout="UnorderedList" CssClass="list-unstyled" /></div>
            </div>
            <div class="d-flex gap-2 mt-3">
                <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="btn btn-success" OnClick="Guardar_Click" />
                <asp:Button runat="server" Text="Cancelar" CssClass="btn btn-outline-secondary" OnClick="Cancelar_Click" />
            </div>
        </div>
    </asp:Panel>
</asp:Content>
