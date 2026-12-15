using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dominio.Entidades.Auditoria
{
    public class AuditoriaUsuario : AuditoriaBase
    {
        public AuditoriaUsuario() : base()
        {
        }

        public AuditoriaUsuario(
            long idAuditoria,
            int idRegistroAfectado,
            int? idUsuario,
            string accion,
            DateTime fechaHora,
            string valoresAnteriores,
            string valoresNuevos,
            string observaciones)
            : base(idAuditoria, idRegistroAfectado, idUsuario,
                  accion, fechaHora, valoresAnteriores,
                  valoresNuevos, observaciones)
        {
        }

        public AuditoriaUsuario(
            int idRegistroAfectado,
            int? idUsuario,
            string accion,
            string valoresAnteriores,
            string valoresNuevos,
            string observaciones)
            : base(idRegistroAfectado, idUsuario, accion,
                  valoresAnteriores, valoresNuevos, observaciones)
        {
        }
    }
}
