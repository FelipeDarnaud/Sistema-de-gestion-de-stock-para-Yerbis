using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dominio.Entidades.Auditoria
{
    public abstract class AuditoriaBase
    {
        public long IdAuditoria { get; set; }
        public int IdRegistroAfectado { get; set; }
        public int? IdUsuario { get; set; }

        public string Accion { get; set; }
        public DateTime FechaHora { get; set; }

        public string ValoresAnteriores { get; set; }
        public string ValoresNuevos { get; set; }
        public string Observaciones { get; set; }

        protected AuditoriaBase()
        {
            IdUsuario = null;

            Accion = string.Empty;
            FechaHora = DateTime.Now;

            ValoresAnteriores = null;
            ValoresNuevos = null;
            Observaciones = null;
        }

        protected AuditoriaBase(
            long idAuditoria,
            int idRegistroAfectado,
            int? idUsuario,
            string accion,
            DateTime fechaHora,
            string valoresAnteriores,
            string valoresNuevos,
            string observaciones)
        {
            IdAuditoria = idAuditoria;
            IdRegistroAfectado = idRegistroAfectado;
            IdUsuario = idUsuario;

            Accion = accion;
            FechaHora = fechaHora;

            ValoresAnteriores = valoresAnteriores;
            ValoresNuevos = valoresNuevos;
            Observaciones = observaciones;
        }

        // Constructor para registrar una auditoría nueva
        protected AuditoriaBase(
            int idRegistroAfectado,
            int? idUsuario,
            string accion,
            string valoresAnteriores,
            string valoresNuevos,
            string observaciones)
        {
            IdRegistroAfectado = idRegistroAfectado;
            IdUsuario = idUsuario;

            Accion = accion;
            FechaHora = DateTime.Now;

            ValoresAnteriores = valoresAnteriores;
            ValoresNuevos = valoresNuevos;
            Observaciones = observaciones;
        }
    }
}
