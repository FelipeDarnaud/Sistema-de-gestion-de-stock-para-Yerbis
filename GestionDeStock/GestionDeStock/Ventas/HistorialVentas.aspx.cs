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
    public partial class HistorialVentas : System.Web.UI.Page
    {

        private bool exportando;
        private Dictionary<int, string> clientes;
        private Dictionary<int, string> formas;
        protected void Page_Load(object sender, EventArgs e)
        {
            btnExportar.Visible = SeguridadWeb.PuedeExportarVentas;
            if (!IsPostBack) Ejecutar(() => {
                Opciones(ddlPago, new FormaPagoService().Listar(), "IdFormaPago", "Nombre", "Todas las formas");
                CargarListado();
                if (SeguridadWeb.PuedeVerDetalleHistorial && !string.IsNullOrEmpty(Request.QueryString["id"])) MostrarDetalle(Id(Request.QueryString["id"]));
            });
        }
        private void CargarNombres()
        {
            if (clientes == null) clientes = new ClienteService().Listar().ToDictionary(c => c.IdCliente, c => (c.Nombre + " " + c.Apellido).Trim());
            if (formas == null) formas = new FormaPagoService().Listar().ToDictionary(f => f.IdFormaPago, f => f.Nombre);
        }
        private string Cliente(Venta v) { return clientes.ContainsKey(v.IdCliente) ? clientes[v.IdCliente] : "Cliente #" + v.IdCliente; }
        private string Pagos(Venta v)
        {
            if (v.Pagos.Count == 0) return v.Total == 0 ? "Sin cobro" : "Sin pagos registrados";
            return string.Join(" / ", v.Pagos.Select(p => formas.ContainsKey(p.IdFormaPago) ? formas[p.IdFormaPago] : "Forma #" + p.IdFormaPago).Distinct());
        }
        private List<Venta> Filtradas()
        {
            CargarNombres();
            DateTime desde = DateTime.MinValue, hasta = DateTime.MaxValue;
            if (txtDesde.Text != "" && !DateTime.TryParseExact(txtDesde.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out desde)) throw new ArgumentException("La fecha desde no es válida.");
            if (txtHasta.Text != "" && !DateTime.TryParseExact(txtHasta.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out hasta)) throw new ArgumentException("La fecha hasta no es válida.");
            if (desde > hasta) throw new ArgumentException("La fecha desde no puede ser posterior a la fecha hasta.");
            string texto = txtBuscar.Text.Trim();
            var lista = new VentaService().ListarConDetalles().Where(v => v.Fecha.Date >= desde.Date && v.Fecha.Date <= hasta.Date
                && (ddlEstado.SelectedValue == "" || v.Estado == ddlEstado.SelectedValue)
                && (ddlPago.SelectedValue == "" || v.Pagos.Any(p => p.IdFormaPago.ToString() == ddlPago.SelectedValue))
                && (texto == "" || v.IdVenta.ToString() == texto.TrimStart('#') || Cliente(v).IndexOf(texto, StringComparison.OrdinalIgnoreCase) >= 0));
            switch (ddlOrden.SelectedValue)
            {
                case "antigua": return lista.OrderBy(v => v.Fecha).ThenBy(v => v.IdVenta).ToList();
                case "mayor": return lista.OrderByDescending(v => v.Total).ThenByDescending(v => v.IdVenta).ToList();
                case "menor": return lista.OrderBy(v => v.Total).ThenByDescending(v => v.IdVenta).ToList();
                default: return lista.OrderByDescending(v => v.Fecha).ThenByDescending(v => v.IdVenta).ToList();
            }
        }
        private void CargarListado()
        {
            var lista = Filtradas(); var confirmadas = lista.Where(v => v.Estado == "Confirmada").ToList();
            litCantidad.Text = lista.Count.ToString(); litFacturacion.Text = confirmadas.Sum(v => v.Total).ToString("C2");
            litPromedio.Text = (confirmadas.Count == 0 ? 0 : confirmadas.Average(v => v.Total)).ToString("C2");
            litHoy.Text = confirmadas.Count(v => v.Fecha.Date == DateTime.Today).ToString();
            gvVentas.DataSource = lista.Select(v => new { Id = v.IdVenta, v.Fecha, Cliente = Cliente(v), Unidades = v.Detalles.Sum(d => d.Cantidad), FormasPago = Pagos(v), v.Total, v.Estado }).ToList(); gvVentas.DataBind();
        }
        protected void Buscar_Click(object sender, EventArgs e) { Ejecutar(() => { gvVentas.PageIndex = 0; pnlDetalle.Visible = false; CargarListado(); }); }
        protected void Limpiar_Click(object sender, EventArgs e) { txtDesde.Text = txtHasta.Text = txtBuscar.Text = ""; ddlPago.SelectedIndex = ddlEstado.SelectedIndex = ddlOrden.SelectedIndex = 0; Buscar_Click(sender, e); }
        protected void gvVentas_PageIndexChanging(object sender, GridViewPageEventArgs e) { Ejecutar(() => { gvVentas.PageIndex = e.NewPageIndex; CargarListado(); }); }
        protected void Ventas_Command(object sender, GridViewCommandEventArgs e) { if (e.CommandName == "VerVenta") Ejecutar(() => MostrarDetalle(Id(e.CommandArgument.ToString()))); }
        private void MostrarDetalle(int id)
        {
            if (!SeguridadWeb.PuedeVerDetalleHistorial)
                throw new InvalidOperationException("Tu grupo no puede consultar el detalle de las ventas.");
            CargarNombres(); var venta = new VentaService().ObtenerPorId(id);
            if (venta == null) throw new InvalidOperationException("La venta no existe.");
            var productos = new ProductoService().Listar().ToDictionary(p => p.IdProducto);
            gvDetalles.DataSource = new DetalleVentaService().ListarPorVenta(id).Select(d => new {
                Codigo = productos.ContainsKey(d.IdProducto) ? productos[d.IdProducto].Codigo : "", Nombre = productos.ContainsKey(d.IdProducto) ? productos[d.IdProducto].Nombre : "Producto #" + d.IdProducto,
                d.Cantidad, d.PrecioUnitario, d.Subtotal }).ToList(); gvDetalles.DataBind();
            var pagos = new DetallePagoVentaService().ListarPorVenta(id);
            gvPagos.DataSource = pagos.Select(p => new { FormaPago = formas.ContainsKey(p.IdFormaPago) ? formas[p.IdFormaPago] : "Forma #" + p.IdFormaPago, p.Importe }).ToList(); gvPagos.DataBind();
            var usuario = new UsuarioService().ObtenerPorId(venta.IdUsuario);
            litTituloDetalle.Text = "Venta #" + id + " · " + venta.Estado;
            litDatos.Text = venta.Fecha.ToString("dd/MM/yyyy HH:mm") + " · " + Cliente(venta) + " · Responsable: " + (usuario == null ? "No disponible" : usuario.Nombre + " " + usuario.Apellido);
            litTotales.Text = "Subtotal: " + venta.Subtotal.ToString("C2") + " · Descuento: " + venta.Descuento.ToString("C2") + " · Total: " + venta.Total.ToString("C2");
            decimal pagado = pagos.Sum(p => p.Importe);
            litEstadoPago.Text = "Pagos registrados: " + pagado.ToString("C2") + (pagado != venta.Total ? " · Diferencia respecto del total: " + (venta.Total - pagado).ToString("C2") : "");
            var movimiento = venta.IdMovimiento.HasValue ? new MovimientoStockService().ObtenerPorId(venta.IdMovimiento.Value) : null;
            litObservaciones.Text = movimiento == null ? "Sin movimiento vinculado." : "Movimiento #" + movimiento.IdMovimiento + " · " + (movimiento.Observaciones ?? "Sin observaciones");
            pnlDetalle.Visible = true;
        }
        protected void Exportar_Click(object sender, EventArgs e)
        {
            Ejecutar(() => {
                if (!SeguridadWeb.PuedeExportarVentas)
                    throw new InvalidOperationException("Tu grupo no tiene permiso para exportar ventas.");
                var lineas = new List<string> { "Numero;Fecha;Cliente;Unidades;Forma de pago;Subtotal;Descuento;Total;Estado" };
                foreach (var v in Filtradas()) lineas.Add(string.Join(";", new[] { v.IdVenta.ToString(), v.Fecha.ToString("dd/MM/yyyy HH:mm"), Cliente(v), v.Detalles.Sum(d => d.Cantidad).ToString("0.###"), Pagos(v), v.Subtotal.ToString("0.00"), v.Descuento.ToString("0.00"), v.Total.ToString("0.00"), v.Estado }.Select(Csv)));
                Response.Clear(); Response.ContentType = "text/csv"; Response.ContentEncoding = System.Text.Encoding.UTF8;
                Response.AddHeader("Content-Disposition", "attachment; filename=ventas-" + DateTime.Today.ToString("yyyyMMdd") + ".csv");
                Response.BinaryWrite(System.Text.Encoding.UTF8.GetPreamble()); Response.Write(string.Join("\r\n", lineas));
                exportando = true; Context.ApplicationInstance.CompleteRequest();
            });
        }
        private static string Csv(string valor)
        {
            valor = valor ?? "";
            if (valor.TrimStart().Length > 0 && "=+-@".IndexOf(valor.TrimStart()[0]) >= 0) valor = "'" + valor;
            return "\"" + valor.Replace("\"", "\"\"") + "\"";
        }
        protected override void Render(System.Web.UI.HtmlTextWriter writer) { if (!exportando) base.Render(writer); }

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
        private void Opciones(DropDownList lista, object datos, string valor, string texto, string primera)
        {
            lista.DataSource = datos; lista.DataValueField = valor; lista.DataTextField = texto; lista.DataBind();
            lista.Items.Insert(0, new ListItem(primera, ""));
        }
    }
}
