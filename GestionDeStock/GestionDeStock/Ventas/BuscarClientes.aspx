<%@ Page Language="C#" EnableSessionState="false" Culture="es-AR" %>
<%@ Import Namespace="System.Web.Script.Serialization" %>
<%@ Import Namespace="GestionDeStock" %>
<%@ Import Namespace="negocio.Servicios.Clientes" %>
<script runat="server">
    protected override void Render(System.Web.UI.HtmlTextWriter writer)
    {
        if (Request.HttpMethod != "POST")
        {
            Response.StatusCode = 405;
            Response.AppendHeader("Allow", "POST");
            return;
        }
        if (!SeguridadWeb.PuedeRegistrarVentas && !SeguridadWeb.PuedeEditarPedidosVentas)
        {
            Response.StatusCode = 403;
            return;
        }
        var coincidencias = new ClienteService().BuscarActivos(Request.Form["q"]);
        Response.ContentType = "application/json";
        Response.Cache.SetNoStore();
        writer.Write(new JavaScriptSerializer().Serialize(new
        {
            Clientes = coincidencias.Take(10).Select(c => new {
                c.IdCliente, Nombre = (c.Nombre + " " + c.Apellido).Trim(), c.Documento
            }).ToList(),
            HayMas = coincidencias.Count > 10
        }));
    }
</script>
