using dominio.Entidades.Ventas;
using dominio.Entidades.Productos;
using negocio.Repositorios.Productos;
using negocio.Repositorios.Ventas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace negocio.Servicios.Ventas
{
    public class DetalleVentaService
    {
        private readonly DetalleVentaRepository repository;
        private readonly VentaRepository ventaRepository;
        private readonly ProductoRepository productoRepository;

        public DetalleVentaService()
        {
            repository = new DetalleVentaRepository();
            ventaRepository = new VentaRepository();
            productoRepository = new ProductoRepository();
        }

        public List<DetalleVenta> ListarPorVenta(int idVenta)
        {
            if (idVenta <= 0)
                throw new ArgumentException(
                    "El identificador de la venta no es válido.");

            return repository.ListarPorVenta(idVenta);
        }

        public DetalleVenta ObtenerPorId(int id)
        {
            if (id <= 0)
                throw new ArgumentException(
                    "El identificador debe ser mayor a cero.");

            return repository.ObtenerPorId(id);
        }

        public int Agregar(DetalleVenta detalle)
        {
            Validar(detalle);
            ValidarVentaPendiente(detalle.IdVenta);

            var producto =
                productoRepository.ObtenerPorId(detalle.IdProducto);

            ValidarProducto(producto);

            detalle.PrecioUnitario = producto.PrecioVentaActual;
            detalle.CostoUnitario = producto.CostoActual;

            CalcularSubtotal(detalle);

            return repository.Agregar(detalle);
        }

        public void Modificar(DetalleVenta detalle)
        {
            Validar(detalle);

            if (detalle.IdDetalleVenta <= 0)
                throw new ArgumentException(
                    "El identificador del detalle no es válido.");

            DetalleVenta existente =
                repository.ObtenerPorId(detalle.IdDetalleVenta);

            if (existente == null)
                throw new InvalidOperationException(
                    "El detalle de venta no existe.");

            // Se conserva la venta original del detalle.
            detalle.IdVenta = existente.IdVenta;

            ValidarVentaPendiente(detalle.IdVenta);

            var producto =
                productoRepository.ObtenerPorId(detalle.IdProducto);

            ValidarProducto(producto);

            detalle.PrecioUnitario = producto.PrecioVentaActual;
            detalle.CostoUnitario = producto.CostoActual;

            CalcularSubtotal(detalle);

            repository.Modificar(detalle);
        }

        public void Eliminar(int id)
        {
            if (id <= 0)
                throw new ArgumentException(
                    "El identificador debe ser mayor a cero.");

            DetalleVenta existente =
                repository.ObtenerPorId(id);

            if (existente == null)
                throw new InvalidOperationException(
                    "El detalle de venta no existe.");

            ValidarVentaPendiente(existente.IdVenta);

            repository.Eliminar(id);
        }

        private void ValidarVentaPendiente(int idVenta)
        {
            Venta venta = ventaRepository.ObtenerPorId(idVenta);

            if (venta == null)
                throw new InvalidOperationException(
                    "La venta seleccionada no existe.");

            if (venta.Estado != "Pendiente")
                throw new InvalidOperationException(
                    "Solo se pueden modificar detalles de ventas pendientes.");
        }

        private void ValidarProducto(
            dominio.Entidades.Productos.Producto producto)
        {
            if (producto == null || !producto.Activo)
                throw new InvalidOperationException(
                    "El producto no existe o está inactivo.");
        }

        private void CalcularSubtotal(DetalleVenta detalle)
        {
            detalle.Subtotal = Math.Round(
                detalle.Cantidad * detalle.PrecioUnitario,
                2,
                MidpointRounding.AwayFromZero);
        }

        private void Validar(DetalleVenta detalle)
        {
            if (detalle == null)
                throw new ArgumentNullException("detalle");

            if (detalle.IdVenta <= 0)
                throw new ArgumentException(
                    "Debe indicar una venta válida.");

            if (detalle.IdProducto <= 0)
                throw new ArgumentException(
                    "Debe indicar un producto válido.");

            if (detalle.Cantidad <= 0)
                throw new ArgumentException(
                    "La cantidad debe ser mayor que cero.");
        }
    }
}
