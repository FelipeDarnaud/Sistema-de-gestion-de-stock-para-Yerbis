using dominio.Entidades.Stock;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dominio.Entidades.Productos
{
    public class Producto
    {
        public int IdProducto { get; set; }
        public int IdCategoria { get; set; }

        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }

        public decimal PrecioVentaActual { get; set; }
        public decimal CostoActual { get; set; }
        public decimal StockActual { get; set; }
        public decimal StockMinimo { get; set; }

        public bool Activo { get; set; }
        public DateTime FechaCreacion { get; set; }

        // Relaciones
        public Categoria Categoria { get; set; }
        public List<DetalleMovimientoStock> Movimientos { get; set; }

        public Producto()
        {
            Codigo = string.Empty;
            Nombre = string.Empty;
            Descripcion = null;

            Activo = true;
            FechaCreacion = DateTime.Now;

            Categoria = null;
            Movimientos = new List<DetalleMovimientoStock>();
        }

        // Constructor completo
        public Producto(int idProducto, int idCategoria,
            string codigo, string nombre, string descripcion,
            decimal precioVentaActual, decimal costoActual,
            decimal stockActual, decimal stockMinimo,
            bool activo, DateTime fechaCreacion)
        {
            IdProducto = idProducto;
            IdCategoria = idCategoria;
            Codigo = codigo;
            Nombre = nombre;
            Descripcion = descripcion;
            PrecioVentaActual = precioVentaActual;
            CostoActual = costoActual;
            StockActual = stockActual;
            StockMinimo = stockMinimo;
            Activo = activo;
            FechaCreacion = fechaCreacion;

            Movimientos = new List<DetalleMovimientoStock>();
        }

        // Constructor para registrar un producto nuevo
        public Producto(int idCategoria, string codigo,
            string nombre, string descripcion,
            decimal precioVentaActual, decimal costoActual,
            decimal stockMinimo)
        {
            IdCategoria = idCategoria;
            Codigo = codigo;
            Nombre = nombre;
            Descripcion = descripcion;
            PrecioVentaActual = precioVentaActual;
            CostoActual = costoActual;
            StockActual = 0;
            StockMinimo = stockMinimo;
            Activo = true;
            FechaCreacion = DateTime.Now;

            Movimientos = new List<DetalleMovimientoStock>();
        }
    }
}
