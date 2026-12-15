using dominio.Entidades.Seguridad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dominio.Entidades.Stock
{
    public class MovimientoStock
    {
        public int IdMovimiento { get; set; }
        public int IdTipoMovimiento { get; set; }
        public int IdUsuario { get; set; }

        public DateTime Fecha { get; set; }
        public string Motivo { get; set; }
        public string Observaciones { get; set; }
        public string Estado { get; set; }

        // Relaciones
        public TipoMovimiento TipoMovimiento { get; set; }
        public Usuario Usuario { get; set; }

        public List<DetalleMovimientoStock> Detalles { get; set; }

        public MovimientoStock()
        {
            Fecha = DateTime.Now;
            Motivo = string.Empty;
            Observaciones = null;
            Estado = "Confirmado";

            Detalles = new List<DetalleMovimientoStock>();
        }

        // Constructor completo
        public MovimientoStock(int idMovimiento,
            int idTipoMovimiento, int idUsuario,
            DateTime fecha, string motivo,
            string observaciones, string estado)
        {
            IdMovimiento = idMovimiento;
            IdTipoMovimiento = idTipoMovimiento;
            IdUsuario = idUsuario;
            Fecha = fecha;
            Motivo = motivo;
            Observaciones = observaciones;
            Estado = estado;

            Detalles = new List<DetalleMovimientoStock>();
        }

        // Constructor para registrar un movimiento
        public MovimientoStock(int idTipoMovimiento,
            int idUsuario, string motivo,
            string observaciones)
        {
            IdTipoMovimiento = idTipoMovimiento;
            IdUsuario = idUsuario;
            Fecha = DateTime.Now;
            Motivo = motivo;
            Observaciones = observaciones;
            Estado = "Pendiente";

            Detalles = new List<DetalleMovimientoStock>();
        }
    }
}
