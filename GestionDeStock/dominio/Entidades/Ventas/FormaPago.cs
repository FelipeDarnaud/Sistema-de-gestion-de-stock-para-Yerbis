using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dominio.Entidades.Ventas
{
    public class FormaPago
    {
        public int IdFormaPago { get; set; }
        public string Nombre { get; set; }
        public bool Activo { get; set; }

        // Relaciones
        public List<DetallePagoVenta> DetallesPagos { get; set; }

        public FormaPago()
        {
            Nombre = string.Empty;
            Activo = true;

            DetallesPagos = new List<DetallePagoVenta>();
        }

        // Constructor completo
        public FormaPago(
            int idFormaPago,
            string nombre,
            bool activo)
        {
            IdFormaPago = idFormaPago;
            Nombre = nombre;
            Activo = activo;

            DetallesPagos = new List<DetallePagoVenta>();
        }

        // Constructor para crear una forma de pago
        public FormaPago(string nombre)
        {
            Nombre = nombre;
            Activo = true;

            DetallesPagos = new List<DetallePagoVenta>();
        }
    }
}
