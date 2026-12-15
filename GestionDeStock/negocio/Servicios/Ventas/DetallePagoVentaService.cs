using dominio.Entidades.Ventas;
using negocio.Acceso_a_datos;
using negocio.Repositorios.Ventas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace negocio.Servicios.Ventas
{
    public class DetallePagoVentaService
    {
        private readonly DetallePagoVentaRepository repository;

        public DetallePagoVentaService()
        {
            repository = new DetallePagoVentaRepository();
        }

        public List<DetallePagoVenta> ListarPorVenta(int idVenta)
        {
            if (idVenta <= 0)
                throw new Exception("El identificador de la venta no es válido.");

            return repository.ListarPorVenta(idVenta);
        }

        public DetallePagoVenta ObtenerPorId(int idDetallePago)
        {
            if (idDetallePago <= 0)
                throw new Exception("El identificador del pago no es válido.");

            return repository.ObtenerPorId(idDetallePago);
        }

        public int Agregar(DetallePagoVenta detalle)
        {
            ValidarDetalle(detalle);
            ValidarVentaPendiente(detalle.IdVenta);
            ValidarFormaPagoActiva(detalle.IdFormaPago);

            return repository.Agregar(detalle);
        }

        public bool Modificar(DetallePagoVenta detalle)
        {
            ValidarDetalle(detalle);

            DetallePagoVenta existente =
                repository.ObtenerPorId(detalle.IdDetallePago);

            if (existente == null)
                throw new Exception("El detalle de pago no existe.");

            // Se conserva la venta original del detalle.
            ValidarVentaPendiente(existente.IdVenta);
            ValidarFormaPagoActiva(detalle.IdFormaPago);

            detalle.IdVenta = existente.IdVenta;

            return repository.Modificar(detalle);
        }

        public bool Eliminar(int idDetallePago)
        {
            if (idDetallePago <= 0)
                throw new Exception("El identificador del pago no es válido.");

            DetallePagoVenta existente =
                repository.ObtenerPorId(idDetallePago);

            if (existente == null)
                throw new Exception("El detalle de pago no existe.");

            ValidarVentaPendiente(existente.IdVenta);

            return repository.Eliminar(idDetallePago);
        }

        private void ValidarDetalle(DetallePagoVenta detalle)
        {
            if (detalle == null)
                throw new Exception("Debe proporcionar un detalle de pago.");

            if (detalle.IdVenta <= 0)
                throw new Exception("Debe indicar una venta válida.");

            if (detalle.IdFormaPago <= 0)
                throw new Exception("Debe indicar una forma de pago válida.");

            if (detalle.Importe <= 0)
                throw new Exception("El importe del pago debe ser mayor que cero.");

            if (detalle.IdDetallePago < 0)
                throw new Exception("El identificador del pago no es válido.");
        }

        private void ValidarVentaPendiente(int idVenta)
        {
            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    @"SELECT Estado
                      FROM dbo.Ventas
                      WHERE IdVenta = @IdVenta");

                datos.setearParametro("@IdVenta", idVenta);
                datos.ejecutarLectura();

                if (!datos.Lector.Read())
                    throw new Exception("La venta indicada no existe.");

                string estado = Convert.ToString(datos.Lector["Estado"]);

                if (estado != "Pendiente")
                    throw new Exception(
                        "Solo se pueden gestionar pagos de ventas pendientes.");
            }
        }

        private void ValidarFormaPagoActiva(int idFormaPago)
        {
            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    @"SELECT Activo
                      FROM dbo.FormasPago
                      WHERE IdFormaPago = @IdFormaPago");

                datos.setearParametro("@IdFormaPago", idFormaPago);
                datos.ejecutarLectura();

                if (!datos.Lector.Read())
                    throw new Exception("La forma de pago indicada no existe.");

                bool activa = Convert.ToBoolean(datos.Lector["Activo"]);

                if (!activa)
                    throw new Exception("La forma de pago seleccionada está inactiva.");
            }
        }
    }
}
