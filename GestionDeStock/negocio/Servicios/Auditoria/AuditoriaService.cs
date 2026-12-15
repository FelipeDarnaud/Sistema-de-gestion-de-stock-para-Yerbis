using dominio.Entidades.Auditoria;
using negocio.Repositorios.Auditoria;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace negocio.Servicios.Auditoria
{
    public class AuditoriaService<T> where T : AuditoriaBase, new()
    {
        private readonly AuditoriaRepository<T> repository;

        public AuditoriaService(AuditoriaRepository<T> repository)
        {
            if (repository == null)
                throw new ArgumentNullException("repository");

            this.repository = repository;
        }

        public List<T> ListarTodos()
        {
            return repository.ListarTodos();
        }

        public List<T> ListarPorRegistroAfectado(int idRegistro)
        {
            if (idRegistro <= 0)
                throw new ArgumentException("El ID del registro debe ser mayor a cero.");

            return repository.ListarPorRegistroAfectado(idRegistro);
        }

        public List<T> ListarPorUsuario(int idUsuario)
        {
            if (idUsuario <= 0)
                throw new ArgumentException("El ID del usuario debe ser mayor a cero.");

            return repository.ListarPorUsuario(idUsuario);
        }

        public long Agregar(T auditoria)
        {
            Validar(auditoria);

            return repository.Agregar(auditoria);
        }

        private void Validar(T auditoria)
        {
            if (auditoria == null)
                throw new ArgumentNullException("auditoria");

            if (auditoria.IdRegistroAfectado <= 0)
                throw new ArgumentException("El registro afectado debe tener un ID válido.");

            if (auditoria.IdUsuario.HasValue && auditoria.IdUsuario.Value <= 0)
                throw new ArgumentException("El ID del usuario debe ser mayor a cero.");

            if (string.IsNullOrWhiteSpace(auditoria.Accion))
                throw new ArgumentException("La acción de auditoría es obligatoria.");

            if (auditoria.Accion.Length > 30)
                throw new ArgumentException("La acción no puede superar los 30 caracteres.");

            if (auditoria.Observaciones != null &&
                auditoria.Observaciones.Length > 500)
            {
                throw new ArgumentException("Las observaciones no pueden superar los 500 caracteres.");
            }
        }
    }
}
