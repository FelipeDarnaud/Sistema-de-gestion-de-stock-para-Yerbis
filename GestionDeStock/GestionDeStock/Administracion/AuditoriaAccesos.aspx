<%@ Page Language="C#" MasterPageFile="~/Paginas/SiteMaster.master" Culture="es-AR" %>
<%@ Import Namespace="GestionDeStock" %>
<%@ Import Namespace="negocio.Servicios.Seguridad" %>
<%@ Import Namespace="negocio.Servicios.Auditoria" %>
<script runat="server">
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack) Cargar();
    }

    protected void Paginar(object sender, GridViewPageEventArgs e)
    {
        gvAccesos.PageIndex = e.NewPageIndex; Cargar();
    }

    private void Cargar()
    {
        var usuarios = new UsuarioService().Listar().ToDictionary(u => u.IdUsuario, u => u.NombreUsuario);
        gvAccesos.DataSource = new AuditoriaAccesoService().ListarTodos()
            .OrderByDescending(a => a.FechaHora).ThenByDescending(a => a.IdAuditoria)
            .Select(a => new
            {
                a.FechaHora, a.Resultado, a.Observaciones,
                Tipo = a.TipoAcceso == "Login" ? "Inicio de sesión" : "Cierre de sesión",
                Usuario = a.IdUsuario.HasValue && usuarios.ContainsKey(a.IdUsuario.Value)
                    ? usuarios[a.IdUsuario.Value] : "Usuario no identificado"
            }).ToList();
        gvAccesos.DataBind();
    }
</script>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <h1 class="h3 fw-bold mb-3">Auditoría de accesos</h1>
    <div class="card border-0 shadow-sm"><div class="card-body table-responsive">
        <asp:GridView ID="gvAccesos" runat="server" CssClass="table table-hover align-middle" GridLines="None"
            AutoGenerateColumns="false" AllowPaging="true" PageSize="20" OnPageIndexChanging="Paginar"
            EmptyDataText="Todavía no hay accesos registrados.">
            <Columns>
                <asp:BoundField DataField="FechaHora" HeaderText="Fecha y hora" DataFormatString="{0:dd/MM/yyyy HH:mm:ss}" />
                <asp:BoundField DataField="Usuario" HeaderText="Usuario" />
                <asp:BoundField DataField="Tipo" HeaderText="Acción" />
                <asp:BoundField DataField="Resultado" HeaderText="Resultado" />
                <asp:BoundField DataField="Observaciones" HeaderText="Observaciones" />
            </Columns>
        </asp:GridView>
    </div></div>
</asp:Content>
