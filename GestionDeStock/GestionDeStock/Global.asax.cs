using System;
using System.Web;
using System.Web.Security;
using negocio.Servicios.Seguridad;

namespace GestionDeStock
{
    public class Global : HttpApplication
    {
        protected void Application_BeginRequest(object sender, EventArgs e)
        {
            if (string.Equals(Request.AppRelativeCurrentExecutionFilePath, "~/Login.aspx", StringComparison.OrdinalIgnoreCase))
                RedirigirAlLogin();
        }

        protected void Application_PostAcquireRequestState(object sender, EventArgs e)
        {
            string ruta = Request.AppRelativeCurrentExecutionFilePath.ToLowerInvariant();
            if (!ruta.EndsWith(".aspx") && ruta != "~/") return;

            Response.Cache.SetNoStore();
            Response.SuppressFormsAuthenticationRedirect = true;
            var identidad = Context.User?.Identity as FormsIdentity;
            if (identidad != null && int.TryParse(identidad.Name, out int id) && id > 0)
            {
                var usuario = new UsuarioService().ObtenerPorId(id);
                string rol = SeguridadWeb.RolPermitido(usuario);
                if (rol != null && identidad.Ticket.UserData == SeguridadWeb.HuellaCredencial(usuario))
                {
                    SeguridadWeb.CargarIdentidad(usuario, rol);
                }
                else
                {
                    FormsAuthentication.SignOut();
                }
            }

            if (ruta == "~/administracion/login.aspx") return;
            if (SeguridadWeb.UsuarioActual == null)
            {
                RedirigirAlLogin();
                return;
            }

            if (ruta == "~/")
            {
                Response.Redirect(VirtualPathUtility.ToAbsolute(SeguridadWeb.Inicio()), false);
                CompleteRequest();
                return;
            }

            if (SeguridadWeb.RequiereCambio(SeguridadWeb.UsuarioActual) && ruta != "~/administracion/cambiarclave.aspx")
            {
                Response.Redirect(VirtualPathUtility.ToAbsolute("~/Administracion/CambiarClave.aspx"), false);
                CompleteRequest();
                return;
            }

            bool permitido = ruta.StartsWith("~/paginas/") && SeguridadWeb.PuedeStock
                || ruta.StartsWith("~/ventas/") && SeguridadWeb.PuedeVentas
                    && (ruta != "~/ventas/registrarventa.aspx" || SeguridadWeb.PuedeRegistrarVentas)
                || ruta == "~/administracion/cambiarclave.aspx"
                || string.Equals(ruta, SeguridadWeb.RutaAccesoLimitado, StringComparison.OrdinalIgnoreCase)
                || ruta.StartsWith("~/administracion/") && SeguridadWeb.EsAdmin;
            if (!permitido)
            {
                Response.Redirect(VirtualPathUtility.ToAbsolute(SeguridadWeb.RutaAccesoLimitado), false);
                CompleteRequest();
            }
        }
        private void RedirigirAlLogin()
        {
            Response.Redirect(VirtualPathUtility.ToAbsolute("~/Administracion/Login.aspx"), false);
            CompleteRequest();
        }
    }
}
