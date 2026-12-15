using dominio.Entidades.Seguridad;
using negocio.Repositorios.Seguridad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace negocio.Servicios.Seguridad
{
    public class RolPermisoService
    {
        private readonly RolPermisoRepository repositorio;
        private readonly RolRepository rolRepository;
        private readonly PermisoRepository permisoRepository;

        public RolPermisoService()
        {
            repositorio = new RolPermisoRepository();
            rolRepository = new RolRepository();
            permisoRepository = new PermisoRepository();
        }

        public List<Permiso> ListarPermisosPorRol(int idRol)
        {
            ValidarId(idRol, "rol");

            Rol rol = rolRepository.ObtenerPorId(idRol);

            if (rol == null)
                throw new Exception("El rol no existe.");

            return repositorio.ListarPermisosPorRol(idRol);
        }

        public List<Rol> ListarRolesPorPermiso(int idPermiso)
        {
            ValidarId(idPermiso, "permiso");

            Permiso permiso =
                permisoRepository.ObtenerPorId(idPermiso);

            if (permiso == null)
                throw new Exception("El permiso no existe.");

            return repositorio.ListarRolesPorPermiso(idPermiso);
        }

        public void Asignar(int idRol, int idPermiso)
        {
            ValidarId(idRol, "rol");
            ValidarId(idPermiso, "permiso");

            Rol rol = rolRepository.ObtenerPorId(idRol);

            if (rol == null)
                throw new Exception("El rol no existe.");

            if (!rol.Activo)
                throw new Exception(
                    "No se pueden asignar permisos a un rol inactivo."
                );

            Permiso permiso =
                permisoRepository.ObtenerPorId(idPermiso);

            if (permiso == null)
                throw new Exception("El permiso no existe.");

            if (repositorio.Existe(idRol, idPermiso))
                throw new Exception(
                    "Este permiso ya está asignado al rol."
                );

            repositorio.Asignar(idRol, idPermiso);
        }

        public void Quitar(int idRol, int idPermiso)
        {
            ValidarId(idRol, "rol");
            ValidarId(idPermiso, "permiso");

            Rol rol = rolRepository.ObtenerPorId(idRol);

            if (rol == null)
                throw new Exception("El rol no existe.");

            Permiso permiso =
                permisoRepository.ObtenerPorId(idPermiso);

            if (permiso == null)
                throw new Exception("El permiso no existe.");

            if (!repositorio.Existe(idRol, idPermiso))
                throw new Exception(
                    "El permiso no está asignado a este rol."
                );

            repositorio.Quitar(idRol, idPermiso);
        }

        private void ValidarId(int id, string tipo)
        {
            if (id <= 0)
                throw new ArgumentException(
                    "El identificador del " + tipo +
                    " debe ser mayor a cero."
                );
        }
    }
}
