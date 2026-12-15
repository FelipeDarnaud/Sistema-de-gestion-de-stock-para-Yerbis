using dominio.Entidades.Seguridad;
using negocio.Acceso_a_datos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace negocio.Repositorios.Seguridad
{
    public class RolPermisoRepository
    {
        public List<Permiso> ListarPermisosPorRol(int idRol)
        {
            List<Permiso> lista = new List<Permiso>();

            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    "SELECT p.IdPermiso, p.Nombre, p.Descripcion " +
                    "FROM Permisos p " +
                    "INNER JOIN RolPermiso rp ON p.IdPermiso = rp.IdPermiso " +
                    "WHERE rp.IdRol = @IdRol " +
                    "ORDER BY p.Nombre"
                );

                datos.setearParametro("@IdRol", idRol);
                datos.ejecutarLectura();

                while (datos.Lector.Read())
                {
                    lista.Add(MapearPermiso(datos.Lector));
                }
            }

            return lista;
        }

        public List<Rol> ListarRolesPorPermiso(int idPermiso)
        {
            List<Rol> lista = new List<Rol>();

            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    "SELECT r.IdRol, r.Nombre, r.Descripcion, r.Activo " +
                    "FROM Roles r " +
                    "INNER JOIN RolPermiso rp ON r.IdRol = rp.IdRol " +
                    "WHERE rp.IdPermiso = @IdPermiso " +
                    "ORDER BY r.Nombre"
                );

                datos.setearParametro("@IdPermiso", idPermiso);
                datos.ejecutarLectura();

                while (datos.Lector.Read())
                {
                    lista.Add(MapearRol(datos.Lector));
                }
            }

            return lista;
        }

        public bool Existe(int idRol, int idPermiso)
        {
            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    "SELECT COUNT(1) FROM RolPermiso " +
                    "WHERE IdRol = @IdRol AND IdPermiso = @IdPermiso"
                );

                datos.setearParametro("@IdRol", idRol);
                datos.setearParametro("@IdPermiso", idPermiso);

                return Convert.ToInt32(datos.ejecutarEscalar()) > 0;
            }
        }

        public void Asignar(int idRol, int idPermiso)
        {
            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    "INSERT INTO RolPermiso (IdRol, IdPermiso) " +
                    "VALUES (@IdRol, @IdPermiso)"
                );

                datos.setearParametro("@IdRol", idRol);
                datos.setearParametro("@IdPermiso", idPermiso);

                datos.ejecutarAccion();
            }
        }

        public void Quitar(int idRol, int idPermiso)
        {
            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    "DELETE FROM RolPermiso " +
                    "WHERE IdRol = @IdRol AND IdPermiso = @IdPermiso"
                );

                datos.setearParametro("@IdRol", idRol);
                datos.setearParametro("@IdPermiso", idPermiso);

                datos.ejecutarAccion();
            }
        }

        private Permiso MapearPermiso(IDataReader lector)
        {
            Permiso permiso = new Permiso();

            permiso.IdPermiso =
                Convert.ToInt32(lector["IdPermiso"]);

            permiso.Nombre =
                Convert.ToString(lector["Nombre"]);

            permiso.Descripcion =
                lector["Descripcion"] == DBNull.Value
                    ? null
                    : Convert.ToString(lector["Descripcion"]);

            return permiso;
        }

        private Rol MapearRol(IDataReader lector)
        {
            Rol rol = new Rol();

            rol.IdRol = Convert.ToInt32(lector["IdRol"]);
            rol.Nombre = Convert.ToString(lector["Nombre"]);

            rol.Descripcion =
                lector["Descripcion"] == DBNull.Value
                    ? null
                    : Convert.ToString(lector["Descripcion"]);

            rol.Activo = Convert.ToBoolean(lector["Activo"]);

            return rol;
        }
    }
}
