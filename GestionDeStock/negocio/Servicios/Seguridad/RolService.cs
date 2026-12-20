using dominio.Entidades.Seguridad;
using negocio.Repositorios.Seguridad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace negocio.Servicios.Seguridad
{
    public class RolService
    {
        private readonly RolRepository repositorio;

        public RolService()
        {
            repositorio = new RolRepository();
        }

        public List<Rol> Listar()
        {
            return repositorio.Listar();
        }

        public Rol ObtenerPorId(int id)
        {
            if (id <= 0)
                throw new ArgumentException(
                    "El identificador debe ser mayor a cero."
                );

            return repositorio.ObtenerPorId(id);
        }

        public int Agregar(Rol rol)
        {
            ValidarRol(rol);

            return repositorio.Agregar(rol);
        }

        public void Modificar(Rol rol)
        {
            ValidarRol(rol);

            if (rol.IdRol <= 0)
                throw new ArgumentException(
                    "El identificador del rol no es válido."
                );

            Rol existente = repositorio.ObtenerPorId(rol.IdRol);

            if (existente == null)
                throw new Exception("El rol no existe.");

            if (!existente.Activo)
                throw new Exception(
                    "No se puede modificar un rol inactivo."
                );

            repositorio.Modificar(rol);
        }

        public void Desactivar(int id)
        {
            if (id <= 0)
                throw new ArgumentException(
                    "El identificador debe ser mayor a cero."
                );

            Rol existente = repositorio.ObtenerPorId(id);

            if (existente == null)
                throw new Exception("El rol no existe.");

            if (!existente.Activo)
                throw new Exception("El rol ya está inactivo.");

            repositorio.Desactivar(id);
        }

        public void Activar(int id)
        {
            Rol existente = ObtenerPorId(id);
            if (existente == null)
                throw new InvalidOperationException("El grupo no existe.");
            if (existente.Activo)
                throw new InvalidOperationException("El grupo ya está activo.");

            repositorio.Activar(id);
        }

        private void ValidarRol(Rol rol)
        {
            if (rol == null)
                throw new ArgumentNullException(
                    "rol",
                    "El rol no puede ser nulo."
                );

            if (string.IsNullOrWhiteSpace(rol.Nombre))
                throw new ArgumentException(
                    "El nombre del rol es obligatorio."
                );

            rol.Nombre = rol.Nombre.Trim();

            if (rol.Nombre.Length > 80)
                throw new ArgumentException(
                    "El nombre no puede superar los 80 caracteres."
                );

            if (!string.IsNullOrWhiteSpace(rol.Descripcion))
            {
                rol.Descripcion = rol.Descripcion.Trim();

                if (rol.Descripcion.Length > 250)
                    throw new ArgumentException(
                        "La descripción no puede superar los 250 caracteres."
                    );
            }
            else
            {
                rol.Descripcion = null;
            }
        }
    }
}
