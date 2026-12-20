using System;
using System.Linq;
using negocio.Servicios.Stock;

namespace GestionDeStock
{
    public partial class Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                CargarResumen();
        }

        private void CargarResumen()
        {
            try
            {
                var resumen = new PanelStockFacade().Cargar(DateTime.Today);
                litTotalProductos.Text = resumen.TotalProductos.ToString();
                litStockBajo.Text = resumen.StockBajo.ToString();
                litSinStock.Text = resumen.SinStock.ToString();
                litValorStock.Text = resumen.ValorStock.ToString("C2");
                litMovimientosRecientes.Text = resumen.MovimientosRecientes.ToString();
                litProveedores.Text = resumen.Proveedores.ToString();

                gvReposicion.DataSource = resumen.Reposicion.Select(p => new
                {
                    p.Codigo,
                    p.Nombre,
                    p.StockActual,
                    p.StockMinimo,
                    Faltante = Math.Max(0m, p.StockMinimo - p.StockActual)
                }).ToList();
                gvReposicion.DataBind();

                gvMovimientos.DataSource = resumen.UltimosMovimientos
                    .Select(m => new
                    {
                        m.IdMovimiento,
                        m.Fecha,
                        Tipo = resumen.TiposMovimiento.TryGetValue(m.IdTipoMovimiento, out string tipo) ? tipo : "Sin tipo registrado",
                        m.Motivo
                    }).ToList();
                gvMovimientos.DataBind();
                phResumen.Visible = true;
            }
            catch (Exception ex)
            {
                pnlError.Visible = true;
                System.Diagnostics.Trace.TraceError("Error al cargar el panel de stock: {0}", ex);
            }
        }
    }
}
