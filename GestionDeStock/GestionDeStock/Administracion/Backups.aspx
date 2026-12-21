<%@ Page Language="C#" MasterPageFile="~/Paginas/SiteMaster.master" Culture="es-AR" Title="Copias de seguridad" %>
<%@ Import Namespace="System.IO" %>
<%@ Import Namespace="System.Web.Security" %>
<%@ Import Namespace="GestionDeStock" %>
<%@ Import Namespace="negocio.Servicios.Administracion" %>
<script runat="server">
    protected void Page_Init(object sender, EventArgs e)
    {
        ExigirAdmin();
        ViewStateUserKey = Request.Cookies[FormsAuthentication.FormsCookieName].Value;
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        abrirUbicacion.Visible = PuedeAbrirUbicacion();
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
        catch (System.Data.SqlClient.SqlException ex) when (ex.Errors.Cast<System.Data.SqlClient.SqlError>().Any(sqlError => sqlError.Number == 3201))
        {
            System.Diagnostics.Trace.TraceError("SQL Server no pudo escribir el respaldo: {0}", ex);
            MostrarError("SQL Server no pudo escribir en la carpeta de respaldos. Verificá los permisos de su servicio o configurá YERBIS_BACKUP_DIR.");
            Cargar();
            return;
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

    protected void AbrirUbicacion(object sender, EventArgs e)
    {
        ExigirAdmin();
        if (!PuedeAbrirUbicacion())
            throw new HttpException(403, "La ubicación se abre desde la computadora que ejecuta Yerbis.");

        try
        {
            string carpeta = CarpetaBackups();
            Directory.CreateDirectory(carpeta);
            using (var explorador = System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = carpeta,
                Verb = "open",
                UseShellExecute = true
            }))
            {
                // El Explorador queda abierto después de devolver la respuesta.
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.TraceError("Error al abrir la ubicación de los respaldos: {0}", ex);
            MostrarError("No se pudo abrir la carpeta de las copias de seguridad.");
        }
    }

    private bool PuedeAbrirUbicacion()
    {
        if (!Request.IsLocal || !Request.Url.IsLoopback || Request.Headers["Forwarded"] != null ||
            Request.Headers["X-Forwarded-For"] != null || Request.Headers["CF-Connecting-IP"] != null)
            return false;
        using (var proceso = System.Diagnostics.Process.GetCurrentProcess())
            return string.Equals(proceso.ProcessName, "iisexpress", StringComparison.OrdinalIgnoreCase);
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

    private static string CarpetaBackups()
    {
        string configurada = Environment.GetEnvironmentVariable("YERBIS_BACKUP_DIR");
        string carpeta = Path.GetFullPath(string.IsNullOrWhiteSpace(configurada)
            ? Path.Combine(HttpRuntime.AppDomainAppPath, "..", "..", "Backups") : configurada.Trim());
        string raizWeb = Path.GetFullPath(HttpRuntime.AppDomainAppPath).TrimEnd(Path.DirectorySeparatorChar)
            + Path.DirectorySeparatorChar;
        if ((carpeta.TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar)
            .StartsWith(raizWeb, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("La carpeta de respaldos tiene que estar fuera de la aplicación web.");
        return carpeta;
    }

    private static BackupService Servicio()
    {
        return new BackupService(CarpetaBackups());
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
        <div class="d-flex flex-wrap gap-2">
            <asp:Button ID="abrirUbicacion" runat="server" Text="Abrir ubicación" CssClass="btn btn-outline-secondary"
                OnClick="AbrirUbicacion" CausesValidation="false" Visible="false" />
            <asp:Button ID="crearBackup" runat="server" Text="Crear copia completa" CssClass="btn btn-primary"
                OnClick="Crear" CausesValidation="false" />
        </div>
    </div>
    <p class="text-muted">Las copias completas se guardan como archivos .bak en la carpeta de respaldos configurada.</p>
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
