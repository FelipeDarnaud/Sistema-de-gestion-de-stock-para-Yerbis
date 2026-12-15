using dominio.Entidades.Seguridad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dominio.Entidades.Auditoria
{
    public class AuditoriaAcceso
    {
        public long IdAuditoria { get; set; }
        public int? IdUsuario { get; set; }

        public string TipoAcceso { get; set; }
        public DateTime FechaHora { get; set; }
        public string Resultado { get; set; }
        public string Observaciones { get; set; }

        // Relación
        public Usuario Usuario { get; set; }

        public AuditoriaAcceso()
        {
            IdUsuario = null;

            TipoAcceso = string.Empty;
            FechaHora = DateTime.Now;
            Resultado = string.Empty;
            Observaciones = null;
        }

        // Constructor completo
        public AuditoriaAcceso(
            long idAuditoria,
            int? idUsuario,
            string tipoAcceso,
            DateTime fechaHora,
            string resultado,
            string observaciones)
        {
            IdAuditoria = idAuditoria;
            IdUsuario = idUsuario;

            TipoAcceso = tipoAcceso;
            FechaHora = fechaHora;
            Resultado = resultado;
            Observaciones = observaciones;
        }

        // Constructor para registrar un acceso
        public AuditoriaAcceso(
            int? idUsuario,
            string tipoAcceso,
            string resultado,
            string observaciones)
        {
            IdUsuario = idUsuario;

            TipoAcceso = tipoAcceso;
            FechaHora = DateTime.Now;
            Resultado = resultado;
            Observaciones = observaciones;
        }
    }
}
