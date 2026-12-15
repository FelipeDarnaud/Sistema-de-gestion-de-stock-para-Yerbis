using dominio.Entidades.Clientes;
using dominio.Entidades.Seguridad;
using dominio.Entidades.Stock;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dominio.Entidades.Ventas
{
    public class Venta
    {
        public int IdVenta { get; set; }
        public int IdCliente { get; set; }
        public int IdUsuario { get; set; }
        public int? IdMovimiento { get; set; }

        public DateTime Fecha { get; set; }

        public decimal Subtotal { get; set; }
        public decimal Descuento { get; set; }
        public decimal Total { get; set; }

        public string Estado { get; set; }

        // Relaciones
        public Cliente Cliente { get; set; }
        public Usuario Usuario { get; set; }
        public MovimientoStock Movimiento { get; set; }

        public List<DetalleVenta> Detalles { get; set; }
        public List<DetallePagoVenta> Pagos { get; set; }

        public Venta()
        {
            IdMovimiento = null;

            Fecha = DateTime.Now;

            Subtotal = 0;
            Descuento = 0;
            Total = 0;

            Estado = "Pendiente";

            Detalles = new List<DetalleVenta>();
            Pagos = new List<DetallePagoVenta>();
        }

        // Constructor completo
        public Venta(
            int idVenta,
            int idCliente,
            int idUsuario,
            int? idMovimiento,
            DateTime fecha,
            decimal subtotal,
            decimal descuento,
            decimal total,
            string estado)
        {
            IdVenta = idVenta;
            IdCliente = idCliente;
            IdUsuario = idUsuario;
            IdMovimiento = idMovimiento;
            Fecha = fecha;

            Subtotal = subtotal;
            Descuento = descuento;
            Total = total;

            Estado = estado;

            Detalles = new List<DetalleVenta>();
            Pagos = new List<DetallePagoVenta>();
        }

        // Constructor para crear una venta nueva
        public Venta(
            int idCliente,
            int idUsuario)
        {
            IdCliente = idCliente;
            IdUsuario = idUsuario;

            IdMovimiento = null;

            Fecha = DateTime.Now;

            Subtotal = 0;
            Descuento = 0;
            Total = 0;

            Estado = "Pendiente";

            Detalles = new List<DetalleVenta>();
            Pagos = new List<DetallePagoVenta>();
        }
    }
}
