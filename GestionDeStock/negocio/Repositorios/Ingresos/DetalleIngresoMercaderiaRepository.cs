using dominio.Entidades.Ingresos;
using negocio.Acceso_a_datos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace negocio.Repositorios.Ingresos
{
    public class DetalleIngresoMercaderiaRepository
    {
        public List<DetalleIngresoMercaderia> ListarPorIngreso(int idIngreso)
        {
            List<DetalleIngresoMercaderia> lista =
                new List<DetalleIngresoMercaderia>();

            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    "SELECT IdDetalleIngreso, IdIngreso, IdProducto, " +
                    "Cantidad, CostoUnitario " +
                    "FROM DetalleIngresoMercaderia " +
                    "WHERE IdIngreso = @IdIngreso " +
                    "ORDER BY IdDetalleIngreso");

                datos.setearParametro("@IdIngreso", idIngreso);
                datos.ejecutarLectura();

                while (datos.Lector.Read())
                {
                    lista.Add(MapearDetalle(datos.Lector));
                }
            }

            return lista;
        }

        public DetalleIngresoMercaderia ObtenerPorId(int id)
        {
            DetalleIngresoMercaderia detalle = null;

            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    "SELECT IdDetalleIngreso, IdIngreso, IdProducto, " +
                    "Cantidad, CostoUnitario " +
                    "FROM DetalleIngresoMercaderia " +
                    "WHERE IdDetalleIngreso = @Id");

                datos.setearParametro("@Id", id);
                datos.ejecutarLectura();

                if (datos.Lector.Read())
                {
                    detalle = MapearDetalle(datos.Lector);
                }
            }

            return detalle;
        }

        public int Agregar(DetalleIngresoMercaderia detalle)
        {
            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    "INSERT INTO DetalleIngresoMercaderia " +
                    "(IdIngreso, IdProducto, Cantidad, CostoUnitario) " +
                    "OUTPUT INSERTED.IdDetalleIngreso " +
                    "VALUES (@IdIngreso, @IdProducto, @Cantidad, @CostoUnitario)");

                datos.setearParametro("@IdIngreso", detalle.IdIngreso);
                datos.setearParametro("@IdProducto", detalle.IdProducto);
                datos.setearParametro("@Cantidad", detalle.Cantidad);
                datos.setearParametro("@CostoUnitario", detalle.CostoUnitario);

                object resultado = datos.ejecutarEscalar();

                return Convert.ToInt32(resultado);
            }
        }

        public void Modificar(DetalleIngresoMercaderia detalle)
        {
            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    "UPDATE DetalleIngresoMercaderia " +
                    "SET IdProducto = @IdProducto, " +
                    "Cantidad = @Cantidad, " +
                    "CostoUnitario = @CostoUnitario " +
                    "WHERE IdDetalleIngreso = @IdDetalleIngreso");

                datos.setearParametro("@IdProducto", detalle.IdProducto);
                datos.setearParametro("@Cantidad", detalle.Cantidad);
                datos.setearParametro("@CostoUnitario", detalle.CostoUnitario);
                datos.setearParametro(
                    "@IdDetalleIngreso", detalle.IdDetalleIngreso);

                datos.ejecutarAccion();
            }
        }

        public void Eliminar(int id)
        {
            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    "DELETE FROM DetalleIngresoMercaderia " +
                    "WHERE IdDetalleIngreso = @Id");

                datos.setearParametro("@Id", id);
                datos.ejecutarAccion();
            }
        }

        private DetalleIngresoMercaderia MapearDetalle(IDataRecord registro)
        {
            DetalleIngresoMercaderia detalle =
                new DetalleIngresoMercaderia();

            detalle.IdDetalleIngreso =
                Convert.ToInt32(registro["IdDetalleIngreso"]);

            detalle.IdIngreso =
                Convert.ToInt32(registro["IdIngreso"]);

            detalle.IdProducto =
                Convert.ToInt32(registro["IdProducto"]);

            detalle.Cantidad =
                Convert.ToDecimal(registro["Cantidad"]);

            detalle.CostoUnitario =
                Convert.ToDecimal(registro["CostoUnitario"]);

            return detalle;
        }
    }
}
