using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using negocio.Servicios.Ventas;
using negocio.Servicios.Productos;
using negocio.Servicios.Clientes;

namespace GestionDeStock.Ventas
{
    public partial class Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;
            IndicadoresPanel.Inicializar(txtDesde, txtHasta);
            CargarResumen();
        }

        protected void Periodo_Click(object sender, EventArgs e) { CargarResumen(); }

        private void CargarResumen()
        {
            pnlMensaje.Visible = false;
            phResumen.Visible = false;
            try
            {
                IndicadoresPanel.LeerPeriodo(txtDesde, txtHasta, out DateTime inicio, out DateTime fin);
                var ventas = new VentaService().ListarConDetalles().Where(v => v.Fecha.Date >= inicio && v.Fecha.Date <= fin).ToList();
                var confirmadas = ventas.Where(v => v.Estado == "Confirmada").ToList();
                var cobros = confirmadas.SelectMany(v => v.Pagos).ToList();
                var productos = new ProductoService().Listar().ToDictionary(p => p.IdProducto, p => p.Nombre);
                var formas = new FormaPagoService().Listar().ToDictionary(f => f.IdFormaPago, f => f.Nombre);
                var clientes = new ClienteService().Listar().ToDictionary(c => c.IdCliente, c => (c.Nombre + " " + c.Apellido).Trim());
                var ranking = confirmadas.SelectMany(v => v.Detalles).GroupBy(d => d.IdProducto).Select(g => new
                {
                    Nombre = productos.TryGetValue(g.Key, out string producto) ? producto : "Producto #" + g.Key,
                    Cantidad = g.Sum(d => d.Cantidad),
                    Importe = g.Sum(d => d.Subtotal)
                }).OrderByDescending(p => p.Cantidad).ThenBy(p => p.Nombre).ToList();

                litPeriodo.Text = "Del " + inicio.ToString("dd/MM/yyyy") + " al " + fin.ToString("dd/MM/yyyy");
                litPanelResumen.Text = IndicadoresPanel.Grafico("ventas-resumen", "Resultados de ventas",
                    "Ventas confirmadas en el período", "Barras",
                    IndicadoresPanel.SerieDe("Importes", "C2", new Dictionary<string, decimal> {
                        { "Facturación", confirmadas.Sum(v => v.Total) },
                        { "Ticket promedio", confirmadas.Count == 0 ? 0m : confirmadas.Average(v => v.Total) },
                        { "Descuentos", confirmadas.Sum(v => v.Descuento) }
                    }),
                    IndicadoresPanel.SerieDe("Operaciones", "#,##0.###", new Dictionary<string, decimal> {
                        { "Ventas confirmadas", confirmadas.Count },
                        { "Clientes con compras", confirmadas.Select(v => v.IdCliente).Distinct().Count() },
                        { "Unidades vendidas", ranking.Sum(p => p.Cantidad) }
                    }),
                    IndicadoresPanel.SerieDe("Cobranza", "C2", new Dictionary<string, decimal> {
                        { "Cobros registrados", cobros.Sum(p => p.Importe) },
                        { "Saldo pendiente", confirmadas.Sum(v => Math.Max(0m, v.Total - v.Pagos.Sum(p => p.Importe))) }
                    }));

                var productosTorta = ranking.Take(8).Select(p => new KeyValuePair<string, decimal>(p.Nombre, p.Cantidad)).ToList();
                if (ranking.Count > 8) productosTorta.Add(new KeyValuePair<string, decimal>("Otros productos", ranking.Skip(8).Sum(p => p.Cantidad)));
                litPanelProductos.Text = IndicadoresPanel.Grafico("ventas-productos", "Productos más vendidos",
                    "Unidades vendidas y subtotales antes del descuento", "Torta",
                    IndicadoresPanel.SerieDe("Unidades", "#,##0.###", productosTorta),
                    IndicadoresPanel.SerieDe("Subtotales", "C2", ranking.Select(p => new KeyValuePair<string, decimal>(p.Nombre, p.Importe))));
                litPanelPagos.Text = IndicadoresPanel.Grafico("ventas-pagos", "Medios de pago",
                    "Cobros vinculados con ventas confirmadas del período", "Torta",
                    IndicadoresPanel.SerieDe("Importe cobrado", "C2", cobros.GroupBy(p => p.IdFormaPago)
                        .Select(g => new KeyValuePair<string, decimal>(
                            formas.TryGetValue(g.Key, out string forma) ? forma : "Medio #" + g.Key, g.Sum(p => p.Importe)))
                        .OrderByDescending(p => p.Value)));

                int dias = (fin - inicio).Days + 1;
                string formato = dias <= 31 ? "dd/MM" : dias <= 120 ? "dd/MM" : dias <= 731 ? "MMM yyyy" : "yyyy";
                var actividad = confirmadas.GroupBy(v => dias <= 31 ? v.Fecha.Date
                    : dias <= 120 ? inicio.AddDays((v.Fecha.Date - inicio).Days / 7 * 7)
                    : dias <= 731 ? new DateTime(v.Fecha.Year, v.Fecha.Month, 1)
                    : new DateTime(v.Fecha.Year, 1, 1)).OrderBy(g => g.Key)
                    .Select(g => new { Fecha = g.Key, Importe = g.Sum(v => v.Total) }).ToList();
                string agrupacion = dias <= 31 ? "Por día" : dias <= 120 ? "Por semana desde la fecha inicial" : dias <= 731 ? "Por mes" : "Por año";
                var importes = actividad.ToDictionary(d => d.Fecha, d => d.Importe);
                var fechas = dias <= 31 ? Enumerable.Range(0, dias).Select(n => inicio.AddDays(n))
                    : dias <= 120 ? Enumerable.Range(0, (dias + 6) / 7).Select(n => inicio.AddDays(n * 7))
                    : dias <= 731 ? Enumerable.Range(0, (fin.Year - inicio.Year) * 12 + fin.Month - inicio.Month + 1)
                        .Select(n => new DateTime(inicio.Year, inicio.Month, 1).AddMonths(n))
                    : actividad.Select(d => d.Fecha);
                litPanelActividad.Text = IndicadoresPanel.Grafico("ventas-actividad", "Facturación del período",
                    agrupacion, "Columnas", IndicadoresPanel.SerieDe("Facturación", "C2", fechas.Select(fecha =>
                        new KeyValuePair<string, decimal>(fecha.ToString(formato, CultureInfo.CurrentCulture),
                            importes.TryGetValue(fecha, out decimal importe) ? importe : 0m))));

                gvProductos.DataSource = ranking.Take(10).ToList();
                gvProductos.DataBind();
                gvUltimas.DataSource = ventas.OrderByDescending(v => v.Fecha).ThenByDescending(v => v.IdVenta).Take(10)
                    .Select(v => new { v.IdVenta, v.Fecha,
                        Cliente = clientes.TryGetValue(v.IdCliente, out string cliente) ? cliente : "Cliente #" + v.IdCliente,
                        v.Total, v.Estado }).ToList();
                gvUltimas.DataBind();
                phResumen.Visible = true;
            }
            catch (ArgumentException ex)
            {
                litMensaje.Text = ex.Message;
                pnlMensaje.Visible = true;
            }
            catch (Exception ex)
            {
                litMensaje.Text = "No se pudo cargar el panel de ventas. Volvé a intentarlo.";
                pnlMensaje.Visible = true;
                System.Diagnostics.Trace.TraceError("Error al cargar el panel de ventas: {0}", ex);
            }
        }
    }
}
