using System;
using System.Collections.Generic;
using System.Linq;
using dominio.Entidades.Productos;
using dominio.Entidades.Stock;
using negocio.Servicios.Productos;
using negocio.Servicios.Proveedores;

namespace negocio.Servicios.Stock
{
    // Facade: el panel pide un solo resumen. La fachada coordina los servicios
    // de productos, movimientos, tipos y proveedores para armarlo.
    public sealed class PanelStockFacade
    {
        public ResumenPanelStock Cargar(DateTime hoy)
        {
            var activos = new ProductoService().Listar().Where(p => p.Activo).ToList();
            var confirmados = new MovimientoStockService().Listar()
                .Where(m => m.Estado == "Confirmado").ToList();
            var tipos = new TipoMovimientoService().Listar()
                .ToDictionary(t => t.IdTipoMovimiento, t => t.Nombre);
            var desde = hoy.Date.AddDays(-6);
            var hasta = hoy.Date.AddDays(1);

            return new ResumenPanelStock
            {
                TotalProductos = activos.Count,
                StockBajo = activos.Count(p => p.StockActual > 0 && p.StockActual <= p.StockMinimo),
                SinStock = activos.Count(p => p.StockActual == 0),
                ValorStock = activos.Sum(p => p.StockActual * p.CostoActual),
                MovimientosRecientes = confirmados.Count(m => m.Fecha >= desde && m.Fecha < hasta),
                Proveedores = new ProveedorService().Listar().Count(p => p.Activo),
                Reposicion = activos.Where(p => p.StockActual == 0 || p.StockActual <= p.StockMinimo)
                    .OrderBy(p => p.StockActual > 0)
                    .ThenByDescending(p => Math.Max(0m, p.StockMinimo - p.StockActual))
                    .ThenBy(p => p.Codigo).Take(5).ToList(),
                UltimosMovimientos = confirmados.OrderByDescending(m => m.Fecha)
                    .ThenByDescending(m => m.IdMovimiento).Take(5).ToList(),
                TiposMovimiento = tipos
            };
        }
    }

    public sealed class ResumenPanelStock
    {
        public int TotalProductos { get; internal set; }
        public int StockBajo { get; internal set; }
        public int SinStock { get; internal set; }
        public decimal ValorStock { get; internal set; }
        public int MovimientosRecientes { get; internal set; }
        public int Proveedores { get; internal set; }
        public IReadOnlyList<Producto> Reposicion { get; internal set; }
        public IReadOnlyList<MovimientoStock> UltimosMovimientos { get; internal set; }
        public IReadOnlyDictionary<int, string> TiposMovimiento { get; internal set; }
    }
}
