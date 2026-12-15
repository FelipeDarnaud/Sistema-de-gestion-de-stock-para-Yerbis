using dominio.Entidades.Ventas;
using negocio.Acceso_a_datos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace negocio.Repositorios.Ventas
{
    public class DetalleVentaRepository
    {
        public List<DetalleVenta> ListarPorVenta(int idVenta)
        {
            List<DetalleVenta> lista = new List<DetalleVenta>();

            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    "SELECT IdDetalleVenta, IdVenta, IdProducto, " +
                    "Cantidad, PrecioUnitario, CostoUnitario, Subtotal " +
                    "FROM DetalleVentas " +
                    "WHERE IdVenta = @IdVenta " +
                    "ORDER BY IdDetalleVenta");

                datos.setearParametro("@IdVenta", idVenta);
                datos.ejecutarLectura();

                while (datos.Lector.Read())
                {
                    lista.Add(MapearDetalle(datos.Lector));
                }
            }

            return lista;
        }

        public DetalleVenta ObtenerPorId(int id)
        {
            DetalleVenta detalle = null;

            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    "SELECT IdDetalleVenta, IdVenta, IdProducto, " +
                    "Cantidad, PrecioUnitario, CostoUnitario, Subtotal " +
                    "FROM DetalleVentas " +
                    "WHERE IdDetalleVenta = @Id");

                datos.setearParametro("@Id", id);
                datos.ejecutarLectura();

                if (datos.Lector.Read())
                {
                    detalle = MapearDetalle(datos.Lector);
                }
            }

            return detalle;
        }

        public int Agregar(DetalleVenta detalle)
        {
            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    "INSERT INTO DetalleVentas " +
                    "(IdVenta, IdProducto, Cantidad, PrecioUnitario, " +
                    "CostoUnitario, Subtotal) " +
                    "OUTPUT INSERTED.IdDetalleVenta " +
                    "VALUES (@IdVenta, @IdProducto, @Cantidad, " +
                    "@PrecioUnitario, @CostoUnitario, @Subtotal)");

                datos.setearParametro("@IdVenta", detalle.IdVenta);
                datos.setearParametro("@IdProducto", detalle.IdProducto);
                datos.setearParametro("@Cantidad", detalle.Cantidad);
                datos.setearParametro("@PrecioUnitario", detalle.PrecioUnitario);
                datos.setearParametro("@CostoUnitario", detalle.CostoUnitario);
                datos.setearParametro("@Subtotal", detalle.Subtotal);

                object resultado = datos.ejecutarEscalar();

                return Convert.ToInt32(resultado);
            }
        }

        public void Modificar(DetalleVenta detalle)
        {
            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    "UPDATE DetalleVentas " +
                    "SET IdProducto = @IdProducto, " +
                    "Cantidad = @Cantidad, " +
                    "PrecioUnitario = @PrecioUnitario, " +
                    "CostoUnitario = @CostoUnitario, " +
                    "Subtotal = @Subtotal " +
                    "WHERE IdDetalleVenta = @IdDetalleVenta");

                datos.setearParametro("@IdProducto", detalle.IdProducto);
                datos.setearParametro("@Cantidad", detalle.Cantidad);
                datos.setearParametro("@PrecioUnitario", detalle.PrecioUnitario);
                datos.setearParametro("@CostoUnitario", detalle.CostoUnitario);
                datos.setearParametro("@Subtotal", detalle.Subtotal);
                datos.setearParametro(
                    "@IdDetalleVenta", detalle.IdDetalleVenta);

                datos.ejecutarAccion();
            }
        }

        public void Eliminar(int id)
        {
            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    "DELETE FROM DetalleVentas " +
                    "WHERE IdDetalleVenta = @Id");

                datos.setearParametro("@Id", id);
                datos.ejecutarAccion();
            }
        }

        private DetalleVenta MapearDetalle(IDataRecord registro)
        {
            DetalleVenta detalle = new DetalleVenta();

            detalle.IdDetalleVenta =
                Convert.ToInt32(registro["IdDetalleVenta"]);

            detalle.IdVenta =
                Convert.ToInt32(registro["IdVenta"]);

            detalle.IdProducto =
                Convert.ToInt32(registro["IdProducto"]);

            detalle.Cantidad =
                Convert.ToDecimal(registro["Cantidad"]);

            detalle.PrecioUnitario =
                Convert.ToDecimal(registro["PrecioUnitario"]);

            detalle.CostoUnitario =
                Convert.ToDecimal(registro["CostoUnitario"]);

            detalle.Subtotal =
                Convert.ToDecimal(registro["Subtotal"]);

            return detalle;
        }
    }
}
