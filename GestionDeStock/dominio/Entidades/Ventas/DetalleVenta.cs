using dominio.Entidades.Productos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dominio.Entidades.Ventas
{
    // Hoja del Composite: representa un solo producto de la venta.
    public class DetalleVenta : IComponenteVenta
    {
        public int IdDetalleVenta { get; set; }
        public int IdVenta { get; set; }
        public int IdProducto { get; set; }

        public decimal Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal CostoUnitario { get; set; }
        public decimal Subtotal { get; set; }

        // Relaciones
        public Venta Venta { get; set; }
        public Producto Producto { get; set; }

        public DetalleVenta()
        {
        }

        // Constructor completo
        public DetalleVenta(
            int idDetalleVenta,
            int idVenta,
            int idProducto,
            decimal cantidad,
            decimal precioUnitario,
            decimal costoUnitario,
            decimal subtotal)
        {
            IdDetalleVenta = idDetalleVenta;
            IdVenta = idVenta;
            IdProducto = idProducto;

            Cantidad = cantidad;
            PrecioUnitario = precioUnitario;
            CostoUnitario = costoUnitario;
            Subtotal = subtotal;
        }

        // Constructor para agregar un producto a una venta
        public DetalleVenta(
            int idProducto,
            decimal cantidad,
            decimal precioUnitario,
            decimal costoUnitario)
        {
            IdProducto = idProducto;
            Cantidad = cantidad;
            PrecioUnitario = precioUnitario;
            CostoUnitario = costoUnitario;

            Subtotal = cantidad * precioUnitario;
        }
    }
}
