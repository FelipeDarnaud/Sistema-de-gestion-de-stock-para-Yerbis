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
    public class UsuarioRepository
    {
        public List<Usuario> Listar()
        {
            List<Usuario> lista = new List<Usuario>();

            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    "SELECT IdUsuario, IdRol, Nombre, Apellido, Email, " +
                    "NombreUsuario, PasswordHash, Activo, FechaCreacion " +
                    "FROM Usuarios ORDER BY Apellido, Nombre"
                );

                datos.ejecutarLectura();

                while (datos.Lector.Read())
                {
                    lista.Add(MapearUsuario(datos.Lector));
                }
            }

            return lista;
        }

        public Usuario ObtenerPorId(int id)
        {
            Usuario usuario = null;

            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    "SELECT IdUsuario, IdRol, Nombre, Apellido, Email, " +
                    "NombreUsuario, PasswordHash, Activo, FechaCreacion " +
                    "FROM Usuarios WHERE IdUsuario = @Id"
                );

                datos.setearParametro("@Id", id);
                datos.ejecutarLectura();

                if (datos.Lector.Read())
                {
                    usuario = MapearUsuario(datos.Lector);
                }
            }

            return usuario;
        }

        public Usuario ObtenerPorNombreUsuario(string nombreUsuario)
        {
            Usuario usuario = null;

            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    "SELECT IdUsuario, IdRol, Nombre, Apellido, Email, " +
                    "NombreUsuario, PasswordHash, Activo, FechaCreacion " +
                    "FROM Usuarios WHERE NombreUsuario = @NombreUsuario"
                );

                datos.setearParametro("@NombreUsuario", nombreUsuario);
                datos.ejecutarLectura();

                if (datos.Lector.Read())
                {
                    usuario = MapearUsuario(datos.Lector);
                }
            }

            return usuario;
        }

        public int Agregar(Usuario usuario)
        {
            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    "INSERT INTO Usuarios " +
                    "(IdRol, Nombre, Apellido, Email, NombreUsuario, PasswordHash) " +
                    "OUTPUT INSERTED.IdUsuario " +
                    "VALUES " +
                    "(@IdRol, @Nombre, @Apellido, @Email, " +
                    "@NombreUsuario, @PasswordHash)"
                );

                CargarParametros(datos, usuario);

                return Convert.ToInt32(datos.ejecutarEscalar());
            }
        }

        public void Modificar(Usuario usuario)
        {
            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    "UPDATE Usuarios SET " +
                    "IdRol = @IdRol, " +
                    "Nombre = @Nombre, " +
                    "Apellido = @Apellido, " +
                    "Email = @Email, " +
                    "NombreUsuario = @NombreUsuario " +
                    "WHERE IdUsuario = @IdUsuario"
                );

                datos.setearParametro("@IdRol", usuario.IdRol);
                datos.setearParametro("@Nombre", usuario.Nombre);
                datos.setearParametro("@Apellido", usuario.Apellido);
                datos.setearParametro(
                    "@Email",
                    (object)usuario.Email ?? DBNull.Value
                );
                datos.setearParametro(
                    "@NombreUsuario",
                    usuario.NombreUsuario
                );
                datos.setearParametro("@IdUsuario", usuario.IdUsuario);

                datos.ejecutarAccion();
            }
        }

        public void CambiarPasswordHash(int idUsuario, string passwordHash)
        {
            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    "UPDATE Usuarios SET PasswordHash = @PasswordHash " +
                    "WHERE IdUsuario = @IdUsuario"
                );

                datos.setearParametro("@PasswordHash", passwordHash);
                datos.setearParametro("@IdUsuario", idUsuario);

                datos.ejecutarAccion();
            }
        }

        public void Desactivar(int id)
        {
            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    "UPDATE Usuarios SET Activo = 0 " +
                    "WHERE IdUsuario = @IdUsuario"
                );

                datos.setearParametro("@IdUsuario", id);
                datos.ejecutarAccion();
            }
        }

        private void CargarParametros(AccesoDatos datos, Usuario usuario)
        {
            datos.setearParametro("@IdRol", usuario.IdRol);
            datos.setearParametro("@Nombre", usuario.Nombre);
            datos.setearParametro("@Apellido", usuario.Apellido);

            datos.setearParametro(
                "@Email",
                (object)usuario.Email ?? DBNull.Value
            );

            datos.setearParametro(
                "@NombreUsuario",
                usuario.NombreUsuario
            );

            datos.setearParametro(
                "@PasswordHash",
                usuario.PasswordHash
            );
        }

        private Usuario MapearUsuario(IDataReader lector)
        {
            Usuario usuario = new Usuario();

            usuario.IdUsuario =
                Convert.ToInt32(lector["IdUsuario"]);

            usuario.IdRol =
                Convert.ToInt32(lector["IdRol"]);

            usuario.Nombre =
                Convert.ToString(lector["Nombre"]);

            usuario.Apellido =
                Convert.ToString(lector["Apellido"]);

            usuario.Email =
                lector["Email"] == DBNull.Value
                    ? null
                    : Convert.ToString(lector["Email"]);

            usuario.NombreUsuario =
                Convert.ToString(lector["NombreUsuario"]);

            usuario.PasswordHash =
                Convert.ToString(lector["PasswordHash"]);

            usuario.Activo =
                Convert.ToBoolean(lector["Activo"]);

            usuario.FechaCreacion =
                Convert.ToDateTime(lector["FechaCreacion"]);

            return usuario;
        }
    }
}
