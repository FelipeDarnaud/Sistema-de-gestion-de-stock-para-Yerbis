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
    public class PermisoRepository
    {
        public List<Permiso> Listar()
        {
            List<Permiso> lista = new List<Permiso>();

            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    "SELECT IdPermiso, Nombre, Descripcion " +
                    "FROM Permisos ORDER BY Nombre"
                );

                datos.ejecutarLectura();

                while (datos.Lector.Read())
                {
                    lista.Add(MapearPermiso(datos.Lector));
                }
            }

            return lista;
        }

        public Permiso ObtenerPorId(int id)
        {
            Permiso permiso = null;

            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    "SELECT IdPermiso, Nombre, Descripcion " +
                    "FROM Permisos WHERE IdPermiso = @Id"
                );

                datos.setearParametro("@Id", id);
                datos.ejecutarLectura();

                if (datos.Lector.Read())
                {
                    permiso = MapearPermiso(datos.Lector);
                }
            }

            return permiso;
        }

        public int Agregar(Permiso permiso)
        {
            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    "INSERT INTO Permisos (Nombre, Descripcion) " +
                    "OUTPUT INSERTED.IdPermiso " +
                    "VALUES (@Nombre, @Descripcion)"
                );

                datos.setearParametro("@Nombre", permiso.Nombre);
                datos.setearParametro(
                    "@Descripcion",
                    (object)permiso.Descripcion ?? DBNull.Value
                );

                return Convert.ToInt32(datos.ejecutarEscalar());
            }
        }

        public void Modificar(Permiso permiso)
        {
            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    "UPDATE Permisos SET Nombre = @Nombre, " +
                    "Descripcion = @Descripcion " +
                    "WHERE IdPermiso = @Id"
                );

                datos.setearParametro("@Nombre", permiso.Nombre);
                datos.setearParametro(
                    "@Descripcion",
                    (object)permiso.Descripcion ?? DBNull.Value
                );
                datos.setearParametro("@Id", permiso.IdPermiso);

                datos.ejecutarAccion();
            }
        }

        public void Eliminar(int id)
        {
            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    "DELETE FROM Permisos WHERE IdPermiso = @Id"
                );

                datos.setearParametro("@Id", id);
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
    }
}
