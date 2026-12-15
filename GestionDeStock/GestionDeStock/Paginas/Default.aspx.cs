using System;
using System.Linq;
using negocio.Servicios.Productos;
using negocio.Servicios.Proveedores;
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
                var activos = new ProductoService().Listar().Where(p => p.Activo).ToList();
                var confirmados = new MovimientoStockService().Listar()
                    .Where(m => m.Estado == "Confirmado").ToList();
                var tipos = new TipoMovimientoService().Listar()
                    .ToDictionary(t => t.IdTipoMovimiento, t => t.Nombre);

                DateTime hoy = DateTime.Today;
                DateTime desde = hoy.AddDays(-6);
                DateTime hasta = hoy.AddDays(1);

                litTotalProductos.Text = activos.Count.ToString();
                litStockBajo.Text = activos.Count(p => p.StockActual > 0 && p.StockActual <= p.StockMinimo).ToString();
                litSinStock.Text = activos.Count(p => p.StockActual == 0).ToString();
                litValorStock.Text = activos.Sum(p => p.StockActual * p.CostoActual).ToString("C2");
                litMovimientosRecientes.Text = confirmados.Count(m => m.Fecha >= desde && m.Fecha < hasta).ToString();
                litProveedores.Text = new ProveedorService().Listar().Count(p => p.Activo).ToString();

                gvReposicion.DataSource = activos.Where(p => p.StockActual == 0 || p.StockActual <= p.StockMinimo)
                    .Select(p => new
                    {
                        p.Codigo,
                        p.Nombre,
                        p.StockActual,
                        p.StockMinimo,
                        Faltante = Math.Max(0m, p.StockMinimo - p.StockActual)
                    })
                    .OrderBy(p => p.StockActual > 0)
                    .ThenByDescending(p => p.Faltante)
                    .ThenBy(p => p.Codigo)
                    .Take(5).ToList();
                gvReposicion.DataBind();

                gvMovimientos.DataSource = confirmados.OrderByDescending(m => m.Fecha)
                    .ThenByDescending(m => m.IdMovimiento)
                    .Take(5)
                    .Select(m => new
                    {
                        m.IdMovimiento,
                        m.Fecha,
                        Tipo = tipos.ContainsKey(m.IdTipoMovimiento) ? tipos[m.IdTipoMovimiento] : "Sin tipo registrado",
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
