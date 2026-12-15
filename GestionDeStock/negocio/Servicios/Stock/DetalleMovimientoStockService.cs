using dominio.Entidades.Stock;
using negocio.Repositorios.Productos;
using negocio.Repositorios.Stock;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace negocio.Servicios.Stock
{
    public class DetalleMovimientoStockService
    {
        private readonly DetalleMovimientoStockRepository repository;
        private readonly MovimientoStockRepository movimientoRepository;
        private readonly ProductoRepository productoRepository;

        public DetalleMovimientoStockService()
        {
            repository = new DetalleMovimientoStockRepository();
            movimientoRepository = new MovimientoStockRepository();
            productoRepository = new ProductoRepository();
        }

        public List<DetalleMovimientoStock> ListarPorMovimiento(
            int idMovimiento)
        {
            if (idMovimiento <= 0)
                throw new ArgumentException(
                    "El identificador del movimiento no es válido.");

            return repository.ListarPorMovimiento(idMovimiento);
        }

        public DetalleMovimientoStock ObtenerPorId(int id)
        {
            if (id <= 0)
                throw new ArgumentException(
                    "El identificador debe ser mayor a cero.");

            return repository.ObtenerPorId(id);
        }

        public int Agregar(DetalleMovimientoStock detalle)
        {
            Validar(detalle);

            MovimientoStock movimiento =
                movimientoRepository.ObtenerPorId(detalle.IdMovimiento);

            if (movimiento == null)
                throw new InvalidOperationException(
                    "El movimiento seleccionado no existe.");

            if (movimiento.Estado != "Pendiente")
                throw new InvalidOperationException(
                    "Solo se pueden agregar detalles a movimientos pendientes.");

            var producto =
                productoRepository.ObtenerPorId(detalle.IdProducto);

            if (producto == null || !producto.Activo)
                throw new InvalidOperationException(
                    "El producto no existe o está inactivo.");

            return repository.Agregar(detalle);
        }

        public void Eliminar(int id)
        {
            if (id <= 0)
                throw new ArgumentException(
                    "El identificador debe ser mayor a cero.");

            DetalleMovimientoStock detalle =
                repository.ObtenerPorId(id);

            if (detalle == null)
                throw new InvalidOperationException(
                    "El detalle de movimiento no existe.");

            MovimientoStock movimiento =
                movimientoRepository.ObtenerPorId(detalle.IdMovimiento);

            if (movimiento == null || movimiento.Estado != "Pendiente")
                throw new InvalidOperationException(
                    "Solo se pueden eliminar detalles de movimientos pendientes.");

            repository.Eliminar(id);
        }

        private void Validar(DetalleMovimientoStock detalle)
        {
            if (detalle == null)
                throw new ArgumentNullException("detalle");

            if (detalle.IdMovimiento <= 0)
                throw new ArgumentException(
                    "Debe indicar un movimiento válido.");

            if (detalle.IdProducto <= 0)
                throw new ArgumentException(
                    "Debe indicar un producto válido.");

            if (detalle.Cantidad <= 0)
                throw new ArgumentException(
                    "La cantidad debe ser mayor que cero.");

            if (detalle.StockAnterior < 0)
                throw new ArgumentException(
                    "El stock anterior no puede ser negativo.");

            if (detalle.StockPosterior < 0)
                throw new ArgumentException(
                    "El stock posterior no puede ser negativo.");
        }
    }
}
