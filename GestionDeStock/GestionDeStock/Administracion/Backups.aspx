<%@ Page Language="C#" MasterPageFile="~/Paginas/SiteMaster.master" Culture="es-AR" Title="Copias de seguridad" %>
<%@ Import Namespace="System.IO" %>
<%@ Import Namespace="System.Web.Security" %>
<%@ Import Namespace="GestionDeStock" %>
<%@ Import Namespace="negocio.Servicios" %>
<script runat="server">
    protected void Page_Init(object sender, EventArgs e)
    {
        ExigirAdmin();
        ViewStateUserKey = Request.Cookies[FormsAuthentication.FormsCookieName].Value;
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            aviso.Visible = Request.QueryString["creado"] == "1";
            Cargar();
        }
    }

    protected void Crear(object sender, EventArgs e)
    {
        ExigirAdmin();
        try
        {
            Server.ScriptTimeout = 330;
            Servicio().Crear();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.TraceError("Error al crear una copia de seguridad: {0}", ex);
            MostrarError("No se pudo confirmar la creación de la copia. Revisá el historial antes de volver a intentar.");
            Cargar();
            return;
        }

        Response.Redirect(ResolveUrl("~/Administracion/Backups.aspx?creado=1"), false);
        Context.ApplicationInstance.CompleteRequest();
    }

    protected void Paginar(object sender, GridViewPageEventArgs e)
    {
        historial.PageIndex = e.NewPageIndex;
        Cargar();
    }

    private void Cargar()
    {
        ExigirAdmin();
        try
        {
            historial.DataSource = Servicio().Listar();
            historial.DataBind();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.TraceError("Error al consultar las copias de seguridad: {0}", ex);
            if (!error.Visible) MostrarError("No se pudo consultar el historial de copias.");
        }
    }

    private static BackupService Servicio()
    {
        string carpeta = Path.GetFullPath(Path.Combine(HttpRuntime.AppDomainAppPath, "..", "..", "Backups"));
        return new BackupService(carpeta);
    }

    private static void ExigirAdmin()
    {
        if (!SeguridadWeb.EsAdmin || SeguridadWeb.RequiereCambio(SeguridadWeb.UsuarioActual))
            throw new HttpException(403, "Acceso restringido a administradores.");
    }

    private void MostrarError(string mensaje)
    {
        error.Text = mensaje;
        error.Visible = true;
    }

    protected string FormatearPeso(long bytes)
    {
        return string.Format("{0:N0} bytes", bytes);
    }
</script>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <div class="d-flex flex-wrap justify-content-between align-items-center gap-3 mb-3">
        <h1 class="h3 fw-bold mb-0">Copias de seguridad</h1>
        <asp:Button ID="crearBackup" runat="server" Text="Crear copia completa" CssClass="btn btn-primary"
            OnClick="Crear" CausesValidation="false" />
    </div>
    <p class="text-muted">Las copias completas se guardan como archivos .bak en la carpeta Backups.</p>
    <asp:Panel ID="aviso" runat="server" Visible="false" CssClass="alert alert-success" role="status">
        Se creó la copia de seguridad.
    </asp:Panel>
    <asp:Label ID="error" runat="server" Visible="false" CssClass="alert alert-danger d-block" role="alert" />
    <div class="card border-0 shadow-sm">
        <div class="card-body table-responsive">
            <asp:GridView ID="historial" runat="server" CssClass="table table-hover align-middle" GridLines="None"
                AutoGenerateColumns="false" AllowPaging="true" PageSize="20" OnPageIndexChanging="Paginar"
                EmptyDataText="Todavía no hay copias de seguridad registradas.">
                <Columns>
                    <asp:BoundField DataField="Fecha" HeaderText="Fecha y hora" DataFormatString="{0:dd/MM/yyyy HH:mm:ss}" />
                    <asp:BoundField DataField="Archivo" HeaderText="Archivo" />
                    <asp:TemplateField HeaderText="Tamaño">
                        <ItemTemplate><%#: FormatearPeso((long)Eval("Bytes")) %></ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Estado">
                        <ItemTemplate><%#: (bool)Eval("Disponible") ? "Disponible" : "Archivo no encontrado en la carpeta actual" %></ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </div>
</asp:Content>
