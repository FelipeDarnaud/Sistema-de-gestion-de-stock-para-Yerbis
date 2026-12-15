<%@ Page Language="C#" MasterPageFile="~/Paginas/SiteMaster.master" Culture="es-AR" %>
<%@ Import Namespace="GestionDeStock" %>
<%@ Import Namespace="negocio.Servicios.Seguridad" %>
<script runat="server">
    protected void Guardar_Click(object sender, EventArgs e)
    {
        if (!Request.IsSecureConnection && !Request.IsLocal)
        {
            error.Text = "Abrí el sistema mediante HTTPS para cambiar la contraseña.";
            return;
        }

        var usuario = SeguridadWeb.UsuarioActual;
        if (!SeguridadWeb.VerificarPassword(actual.Text, usuario.PasswordHash))
        {
            error.Text = "La contraseña actual no es correcta.";
            return;
        }
        if (nueva.Text == actual.Text)
        {
            error.Text = "Elegí una contraseña distinta de la actual.";
            return;
        }
        if (nueva.Text != confirmacion.Text)
        {
            error.Text = "Las contraseñas nuevas no coinciden.";
            return;
        }

        try
        {
            var servicio = new UsuarioService();
            string hash = SeguridadWeb.GenerarHash(nueva.Text);
            servicio.CambiarPasswordHash(usuario.IdUsuario, hash, usuario.IdUsuario);
            System.Web.Security.FormsAuthentication.SignOut();
            Session.Clear();
            Session.Abandon();
            Response.Redirect(ResolveUrl("~/Administracion/Login.aspx"), false);
            Context.ApplicationInstance.CompleteRequest();
        }
        catch (ArgumentException ex)
        {
            error.Text = ex.Message;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.TraceError("Error al cambiar la contraseña: {0}", ex);
            error.Text = "No se pudo cambiar la contraseña. Volvé a intentarlo.";
        }
    }
</script>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <h1 class="h3 fw-bold mb-3">Cambiar contraseña</h1>
    <asp:Panel runat="server" CssClass="card border-0 shadow-sm" style="max-width: 34rem" DefaultButton="btnGuardarClave">
        <div class="card-body">
            <p class="text-secondary">Después de guardar, iniciá sesión con la contraseña nueva.</p>
            <div class="mb-3">
                <asp:Label runat="server" AssociatedControlID="actual" CssClass="form-label" Text="Contraseña actual" />
                <asp:TextBox ID="actual" runat="server" CssClass="form-control" TextMode="Password" MaxLength="128" autocomplete="current-password" />
            </div>
            <div class="mb-3">
                <asp:Label runat="server" AssociatedControlID="nueva" CssClass="form-label" Text="Nueva contraseña (mínimo 12 caracteres)" />
                <asp:TextBox ID="nueva" runat="server" CssClass="form-control" TextMode="Password" MaxLength="128" autocomplete="new-password" />
            </div>
            <div class="mb-3">
                <asp:Label runat="server" AssociatedControlID="confirmacion" CssClass="form-label" Text="Repetir nueva contraseña" />
                <asp:TextBox ID="confirmacion" runat="server" CssClass="form-control" TextMode="Password" MaxLength="128" autocomplete="new-password" />
            </div>
            <p class="text-danger" role="alert"><asp:Literal ID="error" runat="server" Mode="Encode" /></p>
            <asp:Button ID="btnGuardarClave" runat="server" CssClass="btn btn-success" Text="Guardar contraseña" OnClick="Guardar_Click" />
        </div>
    </asp:Panel>
</asp:Content>
