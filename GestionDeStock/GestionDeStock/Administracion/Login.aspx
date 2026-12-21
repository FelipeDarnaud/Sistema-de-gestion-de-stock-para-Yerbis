<%@ Page Language="C#" Culture="es-AR" %>
<%@ Import Namespace="GestionDeStock" %>
<%@ Import Namespace="negocio.Servicios.Seguridad" %>
<script runat="server">
    protected override void OnInit(EventArgs e)
    {
        base.OnInit(e);
        if (Session["ClaveFormularios"] == null) Session["ClaveFormularios"] = Guid.NewGuid().ToString("N");
        ViewStateUserKey = (string)Session["ClaveFormularios"];
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (SeguridadWeb.UsuarioActual != null) IrAlInicio();
    }

    protected void Ingresar_Click(object sender, EventArgs e)
    {
        if (!Request.IsSecureConnection && !Request.IsLocal)
        {
            error.Text = "Abrí el sistema mediante HTTPS para iniciar sesión.";
            return;
        }
        string nombre = usuario.Text.Trim();
        try
        {
            var cuenta = nombre.Length > 0 && nombre.Length <= 60
                ? new UsuarioService().ObtenerPorNombreUsuario(nombre) : null;
            var rol = SeguridadWeb.RolPermitido(cuenta);
            bool valido = SeguridadWeb.VerificarPassword(password.Text, cuenta?.PasswordHash) && rol != null;
            SeguridadWeb.Auditar(cuenta?.IdUsuario, "Login", valido);
            if (!valido)
            {
                error.Text = "Revisá el usuario y la contraseña.";
                return;
            }

            Session.Clear();
            Session.Abandon();
            SeguridadWeb.IniciarSesion(cuenta);
            SeguridadWeb.CargarIdentidad(cuenta, rol);
            IrAlInicio();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.TraceError("Inicio de sesión: {0}", ex);
            error.Text = "No se pudo iniciar sesión. Volvé a intentarlo.";
        }
    }

    private void IrAlInicio()
    {
        Response.Redirect(ResolveUrl(SeguridadWeb.Inicio()), false);
        Context.ApplicationInstance.CompleteRequest();
    }
</script>
<!doctype html>
<html lang="es">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Ingresar a YerbisStock</title>
    <link rel="icon" type="image/jpeg" href="<%= ResolveUrl("~/Content/img/yerbis.jpg") %>" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link href="~/Content/css/site.css" rel="stylesheet" />
</head>
<body class="d-flex align-items-center min-vh-100">
    <main class="container py-4">
        <div class="card shadow-sm border-0 mx-auto" style="max-width: 28rem">
            <form id="formLogin" runat="server" class="card-body p-4 p-md-5">
                <div class="text-success fw-bold mb-2">YerbisStock</div>
                <h1 class="h3 mb-4">Iniciar sesión</h1>
                <div class="mb-3">
                    <asp:Label runat="server" AssociatedControlID="usuario" CssClass="form-label" Text="Usuario" />
                    <asp:TextBox ID="usuario" runat="server" CssClass="form-control" MaxLength="60" autocomplete="username" required="required" />
                </div>
                <div class="mb-3">
                    <asp:Label runat="server" AssociatedControlID="password" CssClass="form-label" Text="Contraseña" />
                    <asp:TextBox ID="password" runat="server" CssClass="form-control" TextMode="Password" MaxLength="128" autocomplete="current-password" required="required" />
                </div>
                <p class="text-danger" role="alert"><asp:Literal ID="error" runat="server" Mode="Encode" /></p>
                <p class="small text-secondary">Si olvidaste tu contraseña, pedile al administrador una clave temporal.</p>
                <asp:Button ID="btnIngresar" runat="server" CssClass="btn btn-success w-100" Text="Ingresar" OnClick="Ingresar_Click" />
            </form>
        </div>
    </main>
</body>
</html>
