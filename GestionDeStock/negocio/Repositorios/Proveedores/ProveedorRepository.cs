using dominio.Entidades.Proveedores;
using negocio.Acceso_a_datos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace negocio.Repositorios.Proveedores
{
    public class ProveedorRepository
    {
        public List<Proveedor> Listar()
        {
            List<Proveedor> lista = new List<Proveedor>();

            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    "SELECT IdProveedor, Nombre, CUIT, Telefono, Email, Direccion, Activo " +
                    "FROM Proveedores ORDER BY Nombre");

                datos.ejecutarLectura();

                while (datos.Lector.Read())
                {
                    lista.Add(MapearProveedor(datos.Lector));
                }
            }

            return lista;
        }

        public Proveedor ObtenerPorId(int id)
        {
            Proveedor proveedor = null;

            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    "SELECT IdProveedor, Nombre, CUIT, Telefono, Email, Direccion, Activo " +
                    "FROM Proveedores WHERE IdProveedor = @IdProveedor");

                datos.setearParametro("@IdProveedor", id);
                datos.ejecutarLectura();

                if (datos.Lector.Read())
                {
                    proveedor = MapearProveedor(datos.Lector);
                }
            }

            return proveedor;
        }

        public int Agregar(Proveedor proveedor)
        {
            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    "INSERT INTO Proveedores (Nombre, CUIT, Telefono, Email, Direccion) " +
                    "OUTPUT INSERTED.IdProveedor " +
                    "VALUES (@Nombre, @CUIT, @Telefono, @Email, @Direccion)");

                CargarParametros(datos, proveedor);

                object resultado = datos.ejecutarEscalar();

                return Convert.ToInt32(resultado);
            }
        }

        public void Modificar(Proveedor proveedor)
        {
            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    "UPDATE Proveedores SET " +
                    "Nombre = @Nombre, " +
                    "CUIT = @CUIT, " +
                    "Telefono = @Telefono, " +
                    "Email = @Email, " +
                    "Direccion = @Direccion " +
                    "WHERE IdProveedor = @IdProveedor");

                datos.setearParametro("@IdProveedor", proveedor.IdProveedor);
                CargarParametros(datos, proveedor);

                datos.ejecutarAccion();
            }
        }

        public bool Activar(int id)
        {
            using (var datos = new AccesoDatos())
            {
                datos.setearConsulta("UPDATE Proveedores SET Activo = 1 WHERE IdProveedor = @IdProveedor");
                datos.setearParametro("@IdProveedor", id);
                return datos.ejecutarAccion() > 0;
            }
        }

        public void Desactivar(int id)
        {
            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    "UPDATE Proveedores SET Activo = 0 " +
                    "WHERE IdProveedor = @IdProveedor");

                datos.setearParametro("@IdProveedor", id);
                datos.ejecutarAccion();
            }
        }

        private void CargarParametros(AccesoDatos datos, Proveedor proveedor)
        {
            datos.setearParametro("@Nombre", proveedor.Nombre);
            datos.setearParametro("@CUIT",
                string.IsNullOrWhiteSpace(proveedor.CUIT)
                    ? (object)DBNull.Value : proveedor.CUIT);

            datos.setearParametro("@Telefono",
                string.IsNullOrWhiteSpace(proveedor.Telefono)
                    ? (object)DBNull.Value : proveedor.Telefono);

            datos.setearParametro("@Email",
                string.IsNullOrWhiteSpace(proveedor.Email)
                    ? (object)DBNull.Value : proveedor.Email);

            datos.setearParametro("@Direccion",
                string.IsNullOrWhiteSpace(proveedor.Direccion)
                    ? (object)DBNull.Value : proveedor.Direccion);
        }

        private Proveedor MapearProveedor(IDataReader lector)
        {
            Proveedor proveedor = new Proveedor();

            proveedor.IdProveedor = Convert.ToInt32(lector["IdProveedor"]);
            proveedor.Nombre = Convert.ToString(lector["Nombre"]);
            proveedor.CUIT = lector["CUIT"] == DBNull.Value
                ? null : Convert.ToString(lector["CUIT"]);
            proveedor.Telefono = lector["Telefono"] == DBNull.Value
                ? null : Convert.ToString(lector["Telefono"]);
            proveedor.Email = lector["Email"] == DBNull.Value
                ? null : Convert.ToString(lector["Email"]);
            proveedor.Direccion = lector["Direccion"] == DBNull.Value
                ? null : Convert.ToString(lector["Direccion"]);
            proveedor.Activo = Convert.ToBoolean(lector["Activo"]);

            return proveedor;
        }
    }
}
