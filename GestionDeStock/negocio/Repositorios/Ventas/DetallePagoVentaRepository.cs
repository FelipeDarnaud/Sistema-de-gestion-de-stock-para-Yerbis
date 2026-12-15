using dominio.Entidades.Ventas;
using negocio.Acceso_a_datos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace negocio.Repositorios.Ventas
{
    public class DetallePagoVentaRepository
    {
        public List<DetallePagoVenta> ListarPorVenta(int idVenta)
        {
            List<DetallePagoVenta> lista = new List<DetallePagoVenta>();

            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    @"SELECT IdDetallePago, IdVenta, IdFormaPago, Importe
                      FROM dbo.DetallePagosVenta
                      WHERE IdVenta = @IdVenta
                      ORDER BY IdDetallePago");

                datos.setearParametro("@IdVenta", idVenta);
                datos.ejecutarLectura();

                while (datos.Lector.Read())
                {
                    lista.Add(Mapear(datos));
                }
            }

            return lista;
        }

        public DetallePagoVenta ObtenerPorId(int idDetallePago)
        {
            DetallePagoVenta detalle = null;

            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    @"SELECT IdDetallePago, IdVenta, IdFormaPago, Importe
                      FROM dbo.DetallePagosVenta
                      WHERE IdDetallePago = @IdDetallePago");

                datos.setearParametro("@IdDetallePago", idDetallePago);
                datos.ejecutarLectura();

                if (datos.Lector.Read())
                {
                    detalle = Mapear(datos);
                }
            }

            return detalle;
        }

        public int Agregar(DetallePagoVenta detalle)
        {
            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    @"INSERT INTO dbo.DetallePagosVenta
                      (IdVenta, IdFormaPago, Importe)
                      VALUES
                      (@IdVenta, @IdFormaPago, @Importe);

                      SELECT CAST(SCOPE_IDENTITY() AS INT);");

                datos.setearParametro("@IdVenta", detalle.IdVenta);
                datos.setearParametro("@IdFormaPago", detalle.IdFormaPago);
                datos.setearParametro("@Importe", detalle.Importe);

                return Convert.ToInt32(datos.ejecutarEscalar());
            }
        }

        public bool Modificar(DetallePagoVenta detalle)
        {
            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    @"UPDATE dbo.DetallePagosVenta
                      SET IdFormaPago = @IdFormaPago,
                          Importe = @Importe
                      WHERE IdDetallePago = @IdDetallePago");

                datos.setearParametro("@IdFormaPago", detalle.IdFormaPago);
                datos.setearParametro("@Importe", detalle.Importe);
                datos.setearParametro("@IdDetallePago", detalle.IdDetallePago);

                return datos.ejecutarAccion() > 0;
            }
        }

        public bool Eliminar(int idDetallePago)
        {
            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    @"DELETE FROM dbo.DetallePagosVenta
                      WHERE IdDetallePago = @IdDetallePago");

                datos.setearParametro("@IdDetallePago", idDetallePago);

                return datos.ejecutarAccion() > 0;
            }
        }

        private DetallePagoVenta Mapear(AccesoDatos datos)
        {
            DetallePagoVenta detalle = new DetallePagoVenta();

            detalle.IdDetallePago = Convert.ToInt32(datos.Lector["IdDetallePago"]);
            detalle.IdVenta = Convert.ToInt32(datos.Lector["IdVenta"]);
            detalle.IdFormaPago = Convert.ToInt32(datos.Lector["IdFormaPago"]);
            detalle.Importe = Convert.ToDecimal(datos.Lector["Importe"]);

            return detalle;
        }
    }
}
