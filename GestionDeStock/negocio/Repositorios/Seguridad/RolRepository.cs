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
    public class RolRepository
    {
        public List<Rol> Listar()
        {
            List<Rol> lista = new List<Rol>();

            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    "SELECT IdRol, Nombre, Descripcion, Activo " +
                    "FROM Roles ORDER BY Nombre"
                );

                datos.ejecutarLectura();

                while (datos.Lector.Read())
                {
                    lista.Add(MapearRol(datos.Lector));
                }
            }

            return lista;
        }

        public Rol ObtenerPorId(int id)
        {
            Rol rol = null;

            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    "SELECT IdRol, Nombre, Descripcion, Activo " +
                    "FROM Roles WHERE IdRol = @Id"
                );

                datos.setearParametro("@Id", id);
                datos.ejecutarLectura();

                if (datos.Lector.Read())
                {
                    rol = MapearRol(datos.Lector);
                }
            }

            return rol;
        }

        public int Agregar(Rol rol)
        {
            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    "INSERT INTO Roles (Nombre, Descripcion) " +
                    "OUTPUT INSERTED.IdRol " +
                    "VALUES (@Nombre, @Descripcion)"
                );

                datos.setearParametro("@Nombre", rol.Nombre);
                datos.setearParametro(
                    "@Descripcion",
                    (object)rol.Descripcion ?? DBNull.Value
                );

                return Convert.ToInt32(datos.ejecutarEscalar());
            }
        }

        public void Modificar(Rol rol)
        {
            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    "UPDATE Roles SET Nombre = @Nombre, " +
                    "Descripcion = @Descripcion " +
                    "WHERE IdRol = @Id"
                );

                datos.setearParametro("@Nombre", rol.Nombre);
                datos.setearParametro(
                    "@Descripcion",
                    (object)rol.Descripcion ?? DBNull.Value
                );
                datos.setearParametro("@Id", rol.IdRol);

                datos.ejecutarAccion();
            }
        }

        public void Desactivar(int id)
        {
            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    "UPDATE Roles SET Activo = 0 WHERE IdRol = @Id"
                );

                datos.setearParametro("@Id", id);
                datos.ejecutarAccion();
            }
        }

        public void Activar(int id)
        {
            using (var datos = new AccesoDatos())
            {
                datos.setearConsulta("UPDATE Roles SET Activo = 1 WHERE IdRol = @Id AND Activo = 0");
                datos.setearParametro("@Id", id);
                datos.ejecutarAccion();
            }
        }

        private Rol MapearRol(IDataReader lector)
        {
            Rol rol = new Rol();

            rol.IdRol = Convert.ToInt32(lector["IdRol"]);
            rol.Nombre = Convert.ToString(lector["Nombre"]);

            rol.Descripcion = lector["Descripcion"] == DBNull.Value
                ? null
                : Convert.ToString(lector["Descripcion"]);

            rol.Activo = Convert.ToBoolean(lector["Activo"]);

            return rol;
        }
    }
}
