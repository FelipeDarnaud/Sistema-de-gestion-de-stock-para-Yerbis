using dominio.Entidades.Clientes;
using negocio.Acceso_a_datos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace negocio.Repositorios.Clientes
{
    public class ClienteRepository
    {
        public List<Cliente> Listar()
        {
            List<Cliente> lista = new List<Cliente>();

            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    "SELECT IdCliente, Nombre, Apellido, Documento, " +
                    "Telefono, Email, Direccion, Activo, FechaCreacion " +
                    "FROM Clientes ORDER BY Nombre, Apellido");

                datos.ejecutarLectura();

                while (datos.Lector.Read())
                {
                    lista.Add(MapearCliente(datos.Lector));
                }
            }

            return lista;
        }

        public List<Cliente> BuscarActivos(string texto)
        {
            var clientes = new List<Cliente>();
            using (var datos = new AccesoDatos())
            {
                datos.setearConsulta(@"
SELECT TOP (11) IdCliente, Nombre, Apellido, Documento
FROM dbo.Clientes
WHERE Activo=1 AND (
    CHARINDEX(@Texto, CONCAT(Nombre, N' ', Apellido) COLLATE Latin1_General_100_CI_AI)>0
    OR CHARINDEX(@Texto, Documento COLLATE Latin1_General_100_CI_AI)>0
)
ORDER BY Nombre, Apellido, IdCliente;");
                datos.setearParametro("@Texto", texto);
                datos.ejecutarLectura();
                while (datos.Lector.Read())
                {
                    var fila = datos.Lector;
                    clientes.Add(new Cliente {
                        IdCliente = fila.GetInt32(0),
                        Nombre = fila.GetString(1),
                        Apellido = fila.IsDBNull(2) ? "" : fila.GetString(2),
                        Documento = fila.IsDBNull(3) ? null : fila.GetString(3)
                    });
                }
            }
            return clientes;
        }

        public Cliente ObtenerPorId(int id)
        {
            Cliente cliente = null;

            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    "SELECT IdCliente, Nombre, Apellido, Documento, " +
                    "Telefono, Email, Direccion, Activo, FechaCreacion " +
                    "FROM Clientes WHERE IdCliente = @IdCliente");

                datos.setearParametro("@IdCliente", id);
                datos.ejecutarLectura();

                if (datos.Lector.Read())
                {
                    cliente = MapearCliente(datos.Lector);
                }
            }

            return cliente;
        }

        public int Agregar(Cliente cliente)
        {
            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    "INSERT INTO Clientes " +
                    "(Nombre, Apellido, Documento, Telefono, Email, Direccion) " +
                    "OUTPUT INSERTED.IdCliente " +
                    "VALUES (@Nombre, @Apellido, @Documento, " +
                    "@Telefono, @Email, @Direccion)");

                CargarParametros(datos, cliente);

                object resultado = datos.ejecutarEscalar();

                return Convert.ToInt32(resultado);
            }
        }

        public void Modificar(Cliente cliente)
        {
            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    "UPDATE Clientes SET " +
                    "Nombre = @Nombre, " +
                    "Apellido = @Apellido, " +
                    "Documento = @Documento, " +
                    "Telefono = @Telefono, " +
                    "Email = @Email, " +
                    "Direccion = @Direccion " +
                    "WHERE IdCliente = @IdCliente");

                datos.setearParametro("@IdCliente", cliente.IdCliente);
                CargarParametros(datos, cliente);

                datos.ejecutarAccion();
            }
        }

        public void Desactivar(int id)
        {
            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    "UPDATE Clientes SET Activo = 0 " +
                    "WHERE IdCliente = @IdCliente");

                datos.setearParametro("@IdCliente", id);
                datos.ejecutarAccion();
            }
        }

        private void CargarParametros(AccesoDatos datos, Cliente cliente)
        {
            datos.setearParametro("@Nombre", cliente.Nombre);

            datos.setearParametro("@Apellido",
                string.IsNullOrWhiteSpace(cliente.Apellido)
                    ? (object)DBNull.Value : cliente.Apellido);

            datos.setearParametro("@Documento",
                string.IsNullOrWhiteSpace(cliente.Documento)
                    ? (object)DBNull.Value : cliente.Documento);

            datos.setearParametro("@Telefono",
                string.IsNullOrWhiteSpace(cliente.Telefono)
                    ? (object)DBNull.Value : cliente.Telefono);

            datos.setearParametro("@Email",
                string.IsNullOrWhiteSpace(cliente.Email)
                    ? (object)DBNull.Value : cliente.Email);

            datos.setearParametro("@Direccion",
                string.IsNullOrWhiteSpace(cliente.Direccion)
                    ? (object)DBNull.Value : cliente.Direccion);
        }

        private Cliente MapearCliente(IDataReader lector)
        {
            Cliente cliente = new Cliente();

            cliente.IdCliente = Convert.ToInt32(lector["IdCliente"]);
            cliente.Nombre = Convert.ToString(lector["Nombre"]);

            cliente.Apellido = lector["Apellido"] == DBNull.Value
                ? null : Convert.ToString(lector["Apellido"]);

            cliente.Documento = lector["Documento"] == DBNull.Value
                ? null : Convert.ToString(lector["Documento"]);

            cliente.Telefono = lector["Telefono"] == DBNull.Value
                ? null : Convert.ToString(lector["Telefono"]);

            cliente.Email = lector["Email"] == DBNull.Value
                ? null : Convert.ToString(lector["Email"]);

            cliente.Direccion = lector["Direccion"] == DBNull.Value
                ? null : Convert.ToString(lector["Direccion"]);

            cliente.Activo = Convert.ToBoolean(lector["Activo"]);
            cliente.FechaCreacion = Convert.ToDateTime(lector["FechaCreacion"]);

            return cliente;
        }
    }
}
