using dominio.Entidades.Productos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dominio.Entidades.Ingresos
{
    public class DetalleIngresoMercaderia
    {
        public int IdDetalleIngreso { get; set; }
        public int IdIngreso { get; set; }
        public int IdProducto { get; set; }

        public decimal Cantidad { get; set; }
        public decimal CostoUnitario { get; set; }

        // Relaciones
        public IngresoMercaderia Ingreso { get; set; }
        public Producto Producto { get; set; }

        public DetalleIngresoMercaderia()
        {
        }

        // Constructor completo
        public DetalleIngresoMercaderia(
            int idDetalleIngreso,
            int idIngreso,
            int idProducto,
            decimal cantidad,
            decimal costoUnitario)
        {
            IdDetalleIngreso = idDetalleIngreso;
            IdIngreso = idIngreso;
            IdProducto = idProducto;
            Cantidad = cantidad;
            CostoUnitario = costoUnitario;
        }

        // Constructor para agregar un producto al ingreso
        public DetalleIngresoMercaderia(
            int idProducto,
            decimal cantidad,
            decimal costoUnitario)
        {
            IdProducto = idProducto;
            Cantidad = cantidad;
            CostoUnitario = costoUnitario;
        }
    }
}
