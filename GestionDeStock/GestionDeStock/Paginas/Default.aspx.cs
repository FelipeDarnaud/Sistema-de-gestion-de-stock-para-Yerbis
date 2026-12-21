using System;
using System.Collections.Generic;
using System.Linq;
using negocio.Servicios.Stock;

namespace GestionDeStock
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
            pnlError.Visible = false;
            phResumen.Visible = false;
            try
            {
                IndicadoresPanel.LeerPeriodo(txtDesde, txtHasta, out DateTime inicio, out DateTime fin);
                var resumen = new PanelStockFacade().Cargar(inicio, fin);
                litPeriodo.Text = "Del " + inicio.ToString("dd/MM/yyyy") + " al " + fin.ToString("dd/MM/yyyy");
                var filas = resumen.StockProyectado.OrderBy(p => p.Virtual >= 0)
                    .ThenBy(p => p.Codigo, StringComparer.OrdinalIgnoreCase).ToList();
                gvProyeccion.DataSource = filas;
                gvProyeccion.DataBind();
                litPanelInventario.Text = IndicadoresPanel.Grafico("stock-inventario", "Disponibilidad del inventario",
                    "Estado actual de los productos activos", "Torta",
                    IndicadoresPanel.SerieDe("Productos", "N0", new Dictionary<string, decimal> {
                        { "Stock suficiente", resumen.TotalProductos - resumen.StockBajo - resumen.SinStock },
                        { "Stock bajo", resumen.StockBajo }, { "Sin stock", resumen.SinStock }
                    }),
                    IndicadoresPanel.SerieDe("Catálogo", "N0", new Dictionary<string, decimal> {
                        { "Productos activos", resumen.TotalProductos }, { "Proveedores activos", resumen.Proveedores },
                        { "Productos con faltante proyectado", filas.Count(p => p.Virtual < 0) }
                    }),
                    IndicadoresPanel.SerieDe("Valor al costo", "C2", new Dictionary<string, decimal> {
                        { "Inventario actual", resumen.ValorStock }
                    }));
                litPanelPedidos.Text = IndicadoresPanel.Grafico("stock-pedidos", "Unidades en tránsito",
                    "Compras en camino y ventas que todavía están por armar", "Barras",
                    IndicadoresPanel.SerieDe("Unidades", "#,##0.###", new Dictionary<string, decimal> {
                        { "En camino", filas.Sum(p => p.EnCamino) }, { "Por armar", filas.Sum(p => p.PorArmar) }
                    }));
                litPanelProyeccion.Text = IndicadoresPanel.Grafico("stock-proyeccion", "Proyección por producto",
                    "Compará las existencias y los pedidos pendientes", "Barras",
                    IndicadoresPanel.SerieDe("Stock virtual", "#,##0.###", filas.Select(p => new KeyValuePair<string, decimal>(p.Codigo, p.Virtual))),
                    IndicadoresPanel.SerieDe("Stock actual", "#,##0.###", filas.Select(p => new KeyValuePair<string, decimal>(p.Codigo, p.Actual))),
                    IndicadoresPanel.SerieDe("Compras en camino", "#,##0.###", filas.Select(p => new KeyValuePair<string, decimal>(p.Codigo, p.EnCamino))),
                    IndicadoresPanel.SerieDe("Ventas por armar", "#,##0.###", filas.Select(p => new KeyValuePair<string, decimal>(p.Codigo, p.PorArmar))));
                litPanelMovimientos.Text = IndicadoresPanel.Grafico("stock-movimientos", "Movimientos confirmados",
                    litPeriodo.Text + " · " + resumen.MovimientosRecientes.ToString("N0") + " movimientos", "Torta",
                    IndicadoresPanel.SerieDe("Movimientos", "N0", resumen.MovimientosPorTipo.OrderByDescending(p => p.Value)
                        .Select(p => new KeyValuePair<string, decimal>(
                            resumen.TiposMovimiento.TryGetValue(p.Key, out string tipo) ? tipo : "Tipo #" + p.Key, p.Value))));

                gvReposicion.DataSource = resumen.Reposicion.Select(p => new {
                    p.Codigo, p.Nombre, p.StockActual, p.StockMinimo,
                    Faltante = Math.Max(0m, p.StockMinimo - p.StockActual)
                }).ToList();
                gvReposicion.DataBind();
                gvMovimientos.DataSource = resumen.UltimosMovimientos.Select(m => new {
                    m.IdMovimiento, m.Fecha,
                    Tipo = resumen.TiposMovimiento.TryGetValue(m.IdTipoMovimiento, out string tipo) ? tipo : "Sin tipo registrado",
                    m.Motivo
                }).ToList();
                gvMovimientos.DataBind();
                phResumen.Visible = true;
            }
            catch (ArgumentException ex)
            {
                litError.Text = ex.Message;
                pnlError.Visible = true;
            }
            catch (Exception ex)
            {
                litError.Text = "No se pudo cargar el panel de stock. Volvé a intentarlo.";
                pnlError.Visible = true;
                System.Diagnostics.Trace.TraceError("Error al cargar el panel de stock: {0}", ex);
            }
        }
    }
}
