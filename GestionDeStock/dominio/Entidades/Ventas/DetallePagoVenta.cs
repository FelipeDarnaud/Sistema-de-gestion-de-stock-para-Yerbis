using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dominio.Entidades.Ventas
{
    public class DetallePagoVenta
    {
        public int IdDetallePago { get; set; }
        public int IdVenta { get; set; }
        public int IdFormaPago { get; set; }

        public decimal Importe { get; set; }

        // Relaciones
        public Venta Venta { get; set; }
        public FormaPago FormaPago { get; set; }

        public DetallePagoVenta()
        {
        }

        // Constructor completo
        public DetallePagoVenta(
            int idDetallePago,
            int idVenta,
            int idFormaPago,
            decimal importe)
        {
            IdDetallePago = idDetallePago;
            IdVenta = idVenta;
            IdFormaPago = idFormaPago;
            Importe = importe;
        }

        // Constructor para registrar un pago
        public DetallePagoVenta(
            int idFormaPago,
            decimal importe)
        {
            IdFormaPago = idFormaPago;
            Importe = importe;
        }
    }
}
