using dominio.Entidades.Seguridad;
using negocio.Repositorios.Seguridad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace negocio.Servicios.Seguridad
{
    public class PermisoService
    {
        private readonly PermisoRepository repositorio;

        public PermisoService()
        {
            repositorio = new PermisoRepository();
        }

        public List<Permiso> Listar()
        {
            return repositorio.Listar();
        }

        public Permiso ObtenerPorId(int id)
        {
            if (id <= 0)
                throw new ArgumentException(
                    "El identificador debe ser mayor a cero."
                );

            return repositorio.ObtenerPorId(id);
        }

        public int Agregar(Permiso permiso)
        {
            ValidarPermiso(permiso);

            return repositorio.Agregar(permiso);
        }

        public void Modificar(Permiso permiso)
        {
            ValidarPermiso(permiso);

            if (permiso.IdPermiso <= 0)
                throw new ArgumentException(
                    "El identificador del permiso no es válido."
                );

            Permiso existente =
                repositorio.ObtenerPorId(permiso.IdPermiso);

            if (existente == null)
                throw new Exception("El permiso no existe.");

            repositorio.Modificar(permiso);
        }

        public void Eliminar(int id)
        {
            if (id <= 0)
                throw new ArgumentException(
                    "El identificador debe ser mayor a cero."
                );

            Permiso existente = repositorio.ObtenerPorId(id);

            if (existente == null)
                throw new Exception("El permiso no existe.");

            repositorio.Eliminar(id);
        }

        private void ValidarPermiso(Permiso permiso)
        {
            if (permiso == null)
                throw new ArgumentNullException(
                    "permiso",
                    "El permiso no puede ser nulo."
                );

            if (string.IsNullOrWhiteSpace(permiso.Nombre))
                throw new ArgumentException(
                    "El nombre del permiso es obligatorio."
                );

            permiso.Nombre = permiso.Nombre.Trim();

            if (permiso.Nombre.Length > 100)
                throw new ArgumentException(
                    "El nombre no puede superar los 100 caracteres."
                );

            if (!string.IsNullOrWhiteSpace(permiso.Descripcion))
            {
                permiso.Descripcion = permiso.Descripcion.Trim();

                if (permiso.Descripcion.Length > 250)
                    throw new ArgumentException(
                        "La descripción no puede superar los 250 caracteres."
                    );
            }
            else
            {
                permiso.Descripcion = null;
            }
        }
    }
}
