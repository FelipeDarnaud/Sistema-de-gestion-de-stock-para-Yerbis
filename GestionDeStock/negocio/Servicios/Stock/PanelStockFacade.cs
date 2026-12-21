using System;
using System.Collections.Generic;
using System.Linq;
using dominio.Entidades.Productos;
using dominio.Entidades.Stock;
using negocio.Repositorios.Stock;
using negocio.Servicios.Productos;
using negocio.Servicios.Proveedores;

namespace negocio.Servicios.Stock
{
    // Facade: el panel pide un solo resumen. La fachada coordina los servicios
    // de productos, movimientos, tipos y proveedores para armarlo.
    public sealed class PanelStockFacade
    {
        public ResumenPanelStock Cargar(DateTime desde, DateTime hasta)
        {
            var activos = new ProductoService().Listar().Where(p => p.Activo).ToList();
            var confirmados = new MovimientoStockService().Listar()
                .Where(m => m.Estado == "Confirmado" && m.Fecha.Date >= desde && m.Fecha.Date <= hasta).ToList();
            var tipos = new TipoMovimientoService().Listar()
                .ToDictionary(t => t.IdTipoMovimiento, t => t.Nombre);
            var cantidades = new MovimientoStockRepository().ObtenerStockProyectado();

            return new ResumenPanelStock
            {
                TotalProductos = activos.Count,
                StockBajo = activos.Count(p => p.StockActual > 0 && p.StockActual <= p.StockMinimo),
                SinStock = activos.Count(p => p.StockActual <= 0),
                ValorStock = activos.Sum(p => Math.Max(0m, p.StockActual) * p.CostoActual),
                MovimientosRecientes = confirmados.Count,
                MovimientosPorTipo = confirmados.GroupBy(m => m.IdTipoMovimiento).ToDictionary(g => g.Key, g => g.Count()),
                StockProyectado = cantidades,
                Proveedores = new ProveedorService().Listar().Count(p => p.Activo),
                Reposicion = activos.Where(p => p.StockActual <= p.StockMinimo)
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
        public IReadOnlyDictionary<int, int> MovimientosPorTipo { get; internal set; }
        public IReadOnlyList<StockProyectadoProducto> StockProyectado { get; internal set; }
        public int Proveedores { get; internal set; }
        public IReadOnlyList<Producto> Reposicion { get; internal set; }
        public IReadOnlyList<MovimientoStock> UltimosMovimientos { get; internal set; }
        public IReadOnlyDictionary<int, string> TiposMovimiento { get; internal set; }
    }
}
