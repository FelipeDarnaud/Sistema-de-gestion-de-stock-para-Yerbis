using dominio.Entidades.Productos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dominio.Entidades.Stock
{
    public class DetalleMovimientoStock
    {
        public int IdDetalleMovimiento { get; set; }
        public int IdMovimiento { get; set; }
        public int IdProducto { get; set; }

        public decimal Cantidad { get; set; }
        public decimal StockAnterior { get; set; }
        public decimal StockPosterior { get; set; }

        // Relaciones
        public MovimientoStock Movimiento { get; set; }
        public Producto Producto { get; set; }

        public DetalleMovimientoStock()
        {
        }

        // Constructor completo
        public DetalleMovimientoStock(
            int idDetalleMovimiento,
            int idMovimiento,
            int idProducto,
            decimal cantidad,
            decimal stockAnterior,
            decimal stockPosterior)
        {
            IdDetalleMovimiento = idDetalleMovimiento;
            IdMovimiento = idMovimiento;
            IdProducto = idProducto;
            Cantidad = cantidad;
            StockAnterior = stockAnterior;
            StockPosterior = stockPosterior;
        }

        // Constructor para agregar un producto al movimiento
        public DetalleMovimientoStock(
            int idProducto,
            decimal cantidad,
            decimal stockAnterior,
            decimal stockPosterior)
        {
            IdProducto = idProducto;
            Cantidad = cantidad;
            StockAnterior = stockAnterior;
            StockPosterior = stockPosterior;
        }
    }
}
