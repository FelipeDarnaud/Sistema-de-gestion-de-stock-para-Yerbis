using System;
using System.Linq;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI.WebControls;
using dominio.Entidades.Ventas;
using negocio.Servicios.Ventas;
using negocio.Servicios.Productos;
using negocio.Servicios.Clientes;
using negocio.Servicios.Seguridad;
using negocio.Servicios.Stock;

namespace GestionDeStock.Ventas
{
    public partial class Default : System.Web.UI.Page
    {

        protected void Page_Load(object sender, EventArgs e) { if (!IsPostBack) Ejecutar(CargarResumen); }
        private void CargarResumen()
        {
            var ventas = new VentaService().ListarConDetalles();
            var confirmadas = ventas.Where(v => v.Estado == "Confirmada").ToList();
            DateTime hoy = DateTime.Today, inicioMes = new DateTime(hoy.Year, hoy.Month, 1);
            var mes = confirmadas.Where(v => v.Fecha >= inicioMes && v.Fecha < inicioMes.AddMonths(1)).ToList();
            litPeriodo.Text = "Mes actual: " + hoy.ToString("MMMM yyyy") + ". Los indicadores incluyen únicamente ventas confirmadas.";
            litHoy.Text = confirmadas.Count(v => v.Fecha.Date == hoy).ToString();
            litMes.Text = mes.Count.ToString(); litFacturacion.Text = mes.Sum(v => v.Total).ToString("C2");
            litPromedio.Text = (mes.Count == 0 ? 0 : mes.Average(v => v.Total)).ToString("C2");
            var semana = Enumerable.Range(0, 7).Select(n => hoy.AddDays(n - 6)).Select(d => new {
                Dia = d.ToString("ddd dd/MM"), Importe = confirmadas.Where(v => v.Fecha.Date == d).Sum(v => v.Total) }).ToList();
            decimal maximo = semana.Max(d => d.Importe);
            rptSemana.DataSource = semana.Select(d => new { d.Dia, d.Importe, Ancho = maximo == 0 ? 0 : (int)Math.Round(d.Importe / maximo * 100) }).ToList(); rptSemana.DataBind();
            var productos = new ProductoService().Listar().ToDictionary(p => p.IdProducto, p => p.Nombre);
            gvProductos.DataSource = confirmadas.SelectMany(v => v.Detalles).GroupBy(d => d.IdProducto)
                .Select(g => new { Nombre = productos.ContainsKey(g.Key) ? productos[g.Key] : "Producto #" + g.Key,
                    Cantidad = g.Sum(d => d.Cantidad), Importe = g.Sum(d => d.Subtotal) })
                .OrderByDescending(p => p.Cantidad).ThenBy(p => p.Nombre).Take(5).ToList(); gvProductos.DataBind();
            var clientes = new ClienteService().Listar().ToDictionary(c => c.IdCliente, c => (c.Nombre + " " + c.Apellido).Trim());
            gvUltimas.DataSource = ventas.OrderByDescending(v => v.Fecha).ThenByDescending(v => v.IdVenta).Take(5)
                .Select(v => new { v.IdVenta, v.Fecha, Cliente = clientes.ContainsKey(v.IdCliente) ? clientes[v.IdCliente] : "Cliente #" + v.IdCliente, v.Total, v.Estado }).ToList(); gvUltimas.DataBind();
        }

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);
            if (Session["ClaveFormularios"] == null) Session["ClaveFormularios"] = Guid.NewGuid().ToString("N");
            ViewStateUserKey = (string)Session["ClaveFormularios"];
        }
        private void Ejecutar(Action accion)
        {
            pnlMensaje.Visible = false;
            try { accion(); }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Error en ventas: {0}", ex);
                var sql = ex as System.Data.SqlClient.SqlException;
                string mensaje = ex is ArgumentException || ex is InvalidOperationException ? ex.Message
                    : sql != null && sql.Number >= 50101 && sql.Number <= 50120 ? sql.Message
                    : "No se pudo completar la operación. Revisá la conexión y volvé a intentarlo.";
                Avisar(mensaje, false);
            }
        }
        private void Avisar(string mensaje, bool correcto)
        {
            litMensaje.Text = mensaje;
            pnlMensaje.CssClass = correcto ? "alert alert-success" : "alert alert-warning";
            pnlMensaje.Visible = true;
        }
        private static int Id(string valor)
        {
            int id;
            if (!int.TryParse(valor, out id) || id <= 0) throw new ArgumentException("Seleccioná una opción válida.");
            return id;
        }
    }
}
