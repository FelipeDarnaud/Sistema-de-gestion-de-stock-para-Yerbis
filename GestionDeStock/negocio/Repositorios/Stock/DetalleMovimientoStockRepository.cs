using dominio.Entidades.Stock;
using negocio.Acceso_a_datos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace negocio.Repositorios.Stock
{
    public class DetalleMovimientoStockRepository
    {
        public List<DetalleMovimientoStock> ListarPorMovimiento(int idMovimiento)
        {
            List<DetalleMovimientoStock> lista =
                new List<DetalleMovimientoStock>();

            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    "SELECT IdDetalleMovimiento, IdMovimiento, IdProducto, " +
                    "Cantidad, StockAnterior, StockPosterior " +
                    "FROM DetalleMovimientoStock " +
                    "WHERE IdMovimiento = @IdMovimiento " +
                    "ORDER BY IdDetalleMovimiento");

                datos.setearParametro("@IdMovimiento", idMovimiento);
                datos.ejecutarLectura();

                while (datos.Lector.Read())
                {
                    lista.Add(MapearDetalle(datos.Lector));
                }
            }

            return lista;
        }

        public DetalleMovimientoStock ObtenerPorId(int id)
        {
            DetalleMovimientoStock detalle = null;

            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    "SELECT IdDetalleMovimiento, IdMovimiento, IdProducto, " +
                    "Cantidad, StockAnterior, StockPosterior " +
                    "FROM DetalleMovimientoStock " +
                    "WHERE IdDetalleMovimiento = @Id");

                datos.setearParametro("@Id", id);
                datos.ejecutarLectura();

                if (datos.Lector.Read())
                {
                    detalle = MapearDetalle(datos.Lector);
                }
            }

            return detalle;
        }

        public int Agregar(DetalleMovimientoStock detalle)
        {
            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    "INSERT INTO DetalleMovimientoStock " +
                    "(IdMovimiento, IdProducto, Cantidad, " +
                    "StockAnterior, StockPosterior) " +
                    "OUTPUT INSERTED.IdDetalleMovimiento " +
                    "VALUES (@IdMovimiento, @IdProducto, @Cantidad, " +
                    "@StockAnterior, @StockPosterior)");

                datos.setearParametro(
                    "@IdMovimiento", detalle.IdMovimiento);

                datos.setearParametro(
                    "@IdProducto", detalle.IdProducto);

                datos.setearParametro("@Cantidad", detalle.Cantidad);
                datos.setearParametro(
                    "@StockAnterior", detalle.StockAnterior);

                datos.setearParametro(
                    "@StockPosterior", detalle.StockPosterior);

                object resultado = datos.ejecutarEscalar();

                return Convert.ToInt32(resultado);
            }
        }

        public void Eliminar(int id)
        {
            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    "DELETE FROM DetalleMovimientoStock " +
                    "WHERE IdDetalleMovimiento = @Id");

                datos.setearParametro("@Id", id);
                datos.ejecutarAccion();
            }
        }

        private DetalleMovimientoStock MapearDetalle(IDataRecord registro)
        {
            DetalleMovimientoStock detalle =
                new DetalleMovimientoStock();

            detalle.IdDetalleMovimiento =
                Convert.ToInt32(registro["IdDetalleMovimiento"]);

            detalle.IdMovimiento =
                Convert.ToInt32(registro["IdMovimiento"]);

            detalle.IdProducto =
                Convert.ToInt32(registro["IdProducto"]);

            detalle.Cantidad =
                Convert.ToDecimal(registro["Cantidad"]);

            detalle.StockAnterior =
                Convert.ToDecimal(registro["StockAnterior"]);

            detalle.StockPosterior =
                Convert.ToDecimal(registro["StockPosterior"]);

            return detalle;
        }
    }
}
