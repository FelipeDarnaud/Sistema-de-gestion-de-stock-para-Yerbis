using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace GestionDeStock
{
    public partial class SiteMaster : System.Web.UI.MasterPage
    {
        public string RecursoVersionado(string ruta)
        {
            var archivo = new System.IO.FileInfo(Server.MapPath(ruta));
            return ResolveUrl(ruta) + "?v=" + archivo.LastWriteTimeUtc.Ticks.ToString(System.Globalization.CultureInfo.InvariantCulture);
        }

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);
            if (Session["ClaveFormularios"] == null) Session["ClaveFormularios"] = Guid.NewGuid().ToString("N");
            Page.ViewStateUserKey = (string)Session["ClaveFormularios"];
            Page.MaintainScrollPositionOnPostBack = true;
        }

        protected void CerrarSesion_Click(object sender, EventArgs e)
        {
            try { SeguridadWeb.Auditar(SeguridadWeb.UsuarioActual.IdUsuario, "Logout", true); }
            catch (Exception ex) { System.Diagnostics.Trace.TraceError("No se pudo auditar el cierre de sesión: {0}", ex); }
            Session.Clear();
            Session.Abandon();
            System.Web.Security.FormsAuthentication.SignOut();
            Response.Redirect(ResolveUrl("~/Administracion/Login.aspx"), false);
            Context.ApplicationInstance.CompleteRequest();
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            string paginaActual = Request.AppRelativeCurrentExecutionFilePath
                .ToLowerInvariant();

            string inicioStock = SeguridadWeb.InicioStock();
            string inicioVentas = SeguridadWeb.InicioVentas();
            navStock.Visible = inicioStock != null;
            navVentas.Visible = inicioVentas != null;
            if (navStock.Visible) navStock.HRef = ResolveUrl(inicioStock);
            if (navVentas.Visible) navVentas.HRef = ResolveUrl(inicioVentas);

            bool estaEnVentas = paginaActual.StartsWith("~/ventas/");

            phStock.Visible = !estaEnVentas && inicioStock != null;
            phVentas.Visible = estaEnVentas && inicioVentas != null;

            if (estaEnVentas)
            {
                litMenuTitulo.Text = "MÓDULO VENTAS";

                navVentas.Attributes["class"] = "module-link active";
                navStock.Attributes["class"] = "module-link";

                if (paginaActual == "~/ventas/default.aspx")
                {
                    linkDashboardVentas.Attributes["class"] = "side-link active";
                }
            }
            else
            {
                litMenuTitulo.Text = SeguridadWeb.PuedeStock ? "MÓDULO STOCK" : "";

                navStock.Attributes["class"] = "module-link active";
                navVentas.Attributes["class"] = "module-link";

                if (paginaActual == "~/paginas/default.aspx")
                {
                    linkDashboardStock.Attributes["class"] = "side-link active";
                }
            }
        }
    }
}