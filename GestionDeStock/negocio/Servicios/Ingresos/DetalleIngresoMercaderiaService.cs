using dominio.Entidades.Ingresos;
using negocio.Repositorios.Ingresos;
using negocio.Repositorios.Productos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace negocio.Servicios.Ingresos
{
    public class DetalleIngresoMercaderiaService
    {
        private readonly DetalleIngresoMercaderiaRepository repository;
        private readonly IngresoMercaderiaRepository ingresoRepository;
        private readonly ProductoRepository productoRepository;

        public DetalleIngresoMercaderiaService()
        {
            repository = new DetalleIngresoMercaderiaRepository();
            ingresoRepository = new IngresoMercaderiaRepository();
            productoRepository = new ProductoRepository();
        }

        public List<DetalleIngresoMercaderia> ListarPorIngreso(int idIngreso)
        {
            if (idIngreso <= 0)
                throw new ArgumentException(
                    "El identificador del ingreso no es válido.");

            return repository.ListarPorIngreso(idIngreso);
        }

        public DetalleIngresoMercaderia ObtenerPorId(int id)
        {
            if (id <= 0)
                throw new ArgumentException(
                    "El identificador debe ser mayor a cero.");

            return repository.ObtenerPorId(id);
        }

        public int Agregar(DetalleIngresoMercaderia detalle)
        {
            Validar(detalle);
            ValidarIngresoPendiente(detalle.IdIngreso);
            ValidarProducto(detalle.IdProducto);

            return repository.Agregar(detalle);
        }

        public void Modificar(DetalleIngresoMercaderia detalle)
        {
            Validar(detalle);

            if (detalle.IdDetalleIngreso <= 0)
                throw new ArgumentException(
                    "El identificador del detalle no es válido.");

            DetalleIngresoMercaderia existente =
                repository.ObtenerPorId(detalle.IdDetalleIngreso);

            if (existente == null)
                throw new InvalidOperationException(
                    "El detalle de ingreso no existe.");

            // Se conserva el ingreso original del detalle.
            detalle.IdIngreso = existente.IdIngreso;

            ValidarIngresoPendiente(detalle.IdIngreso);
            ValidarProducto(detalle.IdProducto);

            repository.Modificar(detalle);
        }

        public void Eliminar(int id)
        {
            if (id <= 0)
                throw new ArgumentException(
                    "El identificador debe ser mayor a cero.");

            DetalleIngresoMercaderia existente =
                repository.ObtenerPorId(id);

            if (existente == null)
                throw new InvalidOperationException(
                    "El detalle de ingreso no existe.");

            ValidarIngresoPendiente(existente.IdIngreso);

            repository.Eliminar(id);
        }

        private void ValidarIngresoPendiente(int idIngreso)
        {
            IngresoMercaderia ingreso =
                ingresoRepository.ObtenerPorId(idIngreso);

            if (ingreso == null)
                throw new InvalidOperationException(
                    "El ingreso seleccionado no existe.");

            if (ingreso.Estado != "Pendiente")
                throw new InvalidOperationException(
                    "Solo se pueden modificar detalles de ingresos pendientes.");
        }

        private void ValidarProducto(int idProducto)
        {
            var producto = productoRepository.ObtenerPorId(idProducto);

            if (producto == null || !producto.Activo)
                throw new InvalidOperationException(
                    "El producto no existe o está inactivo.");
        }

        private void Validar(DetalleIngresoMercaderia detalle)
        {
            if (detalle == null)
                throw new ArgumentNullException("detalle");

            if (detalle.IdIngreso <= 0)
                throw new ArgumentException(
                    "Debe indicar un ingreso válido.");

            if (detalle.IdProducto <= 0)
                throw new ArgumentException(
                    "Debe indicar un producto válido.");

            if (detalle.Cantidad <= 0)
                throw new ArgumentException(
                    "La cantidad debe ser mayor que cero.");

            if (detalle.CostoUnitario < 0)
                throw new ArgumentException(
                    "El costo unitario no puede ser negativo.");
        }
    }
}
