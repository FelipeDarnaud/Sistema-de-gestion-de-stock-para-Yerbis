using dominio.Entidades.Auditoria;
using negocio.Repositorios.Auditoria;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace negocio.Servicios.Auditoria
{
    public class AuditoriaAccesoService
    {
        private readonly AuditoriaAccesoRepository repository;

        public AuditoriaAccesoService()
        {
            repository = new AuditoriaAccesoRepository();
        }

        public List<AuditoriaAcceso> ListarTodos()
        {
            return repository.ListarTodos();
        }

        public List<AuditoriaAcceso> ListarPorUsuario(int idUsuario)
        {
            if (idUsuario <= 0)
                throw new ArgumentException("El ID del usuario debe ser mayor a cero.");

            return repository.ListarPorUsuario(idUsuario);
        }

        public List<AuditoriaAcceso> ListarPorTipo(string tipoAcceso)
        {
            ValidarTipoAcceso(tipoAcceso);

            return repository.ListarPorTipo(tipoAcceso);
        }

        public List<AuditoriaAcceso> ListarPorResultado(string resultado)
        {
            ValidarResultado(resultado);

            return repository.ListarPorResultado(resultado);
        }

        public long RegistrarAcceso(AuditoriaAcceso auditoria)
        {
            Validar(auditoria);

            return repository.Agregar(auditoria);
        }

        private void Validar(AuditoriaAcceso auditoria)
        {
            if (auditoria == null)
                throw new ArgumentNullException("auditoria");

            if (auditoria.IdUsuario.HasValue &&
                auditoria.IdUsuario.Value <= 0)
            {
                throw new ArgumentException("El ID del usuario debe ser mayor a cero.");
            }

            ValidarTipoAcceso(auditoria.TipoAcceso);
            ValidarResultado(auditoria.Resultado);

            if (auditoria.Observaciones != null &&
                auditoria.Observaciones.Length > 500)
            {
                throw new ArgumentException(
                    "Las observaciones no pueden superar los 500 caracteres.");
            }
        }

        private void ValidarTipoAcceso(string tipoAcceso)
        {
            if (tipoAcceso != "Login" && tipoAcceso != "Logout")
            {
                throw new ArgumentException(
                    "El tipo de acceso debe ser Login o Logout.");
            }
        }

        private void ValidarResultado(string resultado)
        {
            if (resultado != "Exitoso" && resultado != "Fallido")
            {
                throw new ArgumentException(
                    "El resultado debe ser Exitoso o Fallido.");
            }
        }
    }
}
