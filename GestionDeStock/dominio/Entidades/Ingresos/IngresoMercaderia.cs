using dominio.Entidades.Proveedores;
using dominio.Entidades.Seguridad;
using dominio.Entidades.Stock;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dominio.Entidades.Ingresos
{
    public class IngresoMercaderia
    {
        public int IdIngreso { get; set; }
        public int RevisionPedido { get; set; }
        public int IdProveedor { get; set; }
        public int IdUsuario { get; set; }

        public int? IdMovimiento { get; set; }

        public DateTime Fecha { get; set; }
        public string NumeroComprobante { get; set; }
        public string Observaciones { get; set; }
        public string Estado { get; set; }

        // Relaciones
        public Proveedor Proveedor { get; set; }
        public Usuario Usuario { get; set; }
        public MovimientoStock Movimiento { get; set; }

        public List<DetalleIngresoMercaderia> Detalles { get; set; }

        public IngresoMercaderia()
        {
            Fecha = DateTime.Now;
            NumeroComprobante = null;
            Observaciones = null;
            Estado = "Pendiente";

            IdMovimiento = null;

            Detalles = new List<DetalleIngresoMercaderia>();
        }

        // Constructor completo
        public IngresoMercaderia(
            int idIngreso,
            int idProveedor,
            int idUsuario,
            int? idMovimiento,
            DateTime fecha,
            string numeroComprobante,
            string observaciones,
            string estado)
        {
            IdIngreso = idIngreso;
            IdProveedor = idProveedor;
            IdUsuario = idUsuario;
            IdMovimiento = idMovimiento;
            Fecha = fecha;
            NumeroComprobante = numeroComprobante;
            Observaciones = observaciones;
            Estado = estado;

            Detalles = new List<DetalleIngresoMercaderia>();
        }

        // Constructor para registrar un ingreso nuevo
        public IngresoMercaderia(
            int idProveedor,
            int idUsuario,
            string numeroComprobante,
            string observaciones)
        {
            IdProveedor = idProveedor;
            IdUsuario = idUsuario;

            IdMovimiento = null;
            Fecha = DateTime.Now;
            NumeroComprobante = numeroComprobante;
            Observaciones = observaciones;
            Estado = "Pendiente";

            Detalles = new List<DetalleIngresoMercaderia>();
        }
    }
}
