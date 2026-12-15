using dominio.Entidades.Ventas;
using negocio.Repositorios.Clientes;
using negocio.Repositorios.Seguridad;
using negocio.Repositorios.Ventas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace negocio.Servicios.Ventas
{
    public class VentaService
    {
        private readonly VentaRepository repository;
        private readonly ClienteRepository clienteRepository;
        private readonly UsuarioRepository usuarioRepository;

        public VentaService()
        {
            repository = new VentaRepository();
            clienteRepository = new ClienteRepository();
            usuarioRepository = new UsuarioRepository();
        }

        public List<Venta> Listar()
        {
            return repository.Listar();
        }

        public Venta ObtenerPorId(int id)
        {
            if (id <= 0)
                throw new ArgumentException(
                    "El identificador debe ser mayor a cero.");

            return repository.ObtenerPorId(id);
        }

        public int Agregar(Venta venta)
        {
            Validar(venta);
            ValidarRelaciones(venta);

            return repository.Agregar(venta);
        }

        public void ModificarCliente(int idVenta, int idCliente)
        {
            if (idVenta <= 0)
                throw new ArgumentException(
                    "El identificador de la venta no es válido.");

            if (idCliente <= 0)
                throw new ArgumentException(
                    "Debe seleccionar un cliente válido.");

            Venta existente = repository.ObtenerPorId(idVenta);

            if (existente == null)
                throw new InvalidOperationException(
                    "La venta seleccionada no existe.");

            if (existente.Estado != "Pendiente")
                throw new InvalidOperationException(
                    "Solo se puede modificar el cliente de una venta pendiente.");

            var cliente = clienteRepository.ObtenerPorId(idCliente);

            if (cliente == null || !cliente.Activo)
                throw new InvalidOperationException(
                    "El cliente no existe o está inactivo.");

            repository.ModificarCliente(idVenta, idCliente);
        }

        private void ValidarRelaciones(Venta venta)
        {
            var cliente =
                clienteRepository.ObtenerPorId(venta.IdCliente);

            if (cliente == null || !cliente.Activo)
                throw new InvalidOperationException(
                    "El cliente no existe o está inactivo.");

            var usuario =
                usuarioRepository.ObtenerPorId(venta.IdUsuario);

            if (usuario == null || !usuario.Activo)
                throw new InvalidOperationException(
                    "El usuario responsable no existe o está inactivo.");
        }

        private void Validar(Venta venta)
        {
            if (venta == null)
                throw new ArgumentNullException("venta");

            if (venta.IdCliente <= 0)
                throw new ArgumentException(
                    "Debe seleccionar un cliente válido.");

            if (venta.IdUsuario <= 0)
                throw new ArgumentException(
                    "Debe indicar un usuario responsable válido.");
        }

        public List<Venta> ListarConDetalles()
        {
            return repository.ListarConDetalles();
        }

        // Recibe precios esperados para detectar cambios desde que se armó el carrito.
        // El repositorio toma precios y costos reales bajo bloqueo al confirmar.
        public int RegistrarConfirmada(Venta venta, List<DetalleVenta> detalles,
            int idFormaPago, decimal porcentajeDescuento, string observaciones)
        {
            Validar(venta);
            ValidarRelaciones(venta);
            if (idFormaPago <= 0) throw new ArgumentException("Seleccioná una forma de pago.");
            if (porcentajeDescuento < 0 || porcentajeDescuento > 100 || decimal.Round(porcentajeDescuento, 2) != porcentajeDescuento)
                throw new ArgumentException("El descuento debe estar entre 0 y 100 y tener hasta dos decimales.");
            if (observaciones != null && observaciones.Trim().Length > 500)
                throw new ArgumentException("Las observaciones no pueden superar los 500 caracteres.");
            if (detalles == null || detalles.Count == 0)
                throw new ArgumentException("Agregá al menos un producto a la venta.");
            if (detalles.Any(d => d == null || d.IdProducto <= 0 || d.Cantidad <= 0 || d.Cantidad >= 1000000000000000m || decimal.Round(d.Cantidad, 3) != d.Cantidad))
                throw new ArgumentException("Las cantidades deben ser positivas y tener hasta tres decimales.");
            if (detalles.Any(d => d.PrecioUnitario < 0 || d.PrecioUnitario >= 10000000000000000m || decimal.Round(d.PrecioUnitario, 2) != d.PrecioUnitario))
                throw new ArgumentException("Los precios del carrito no son válidos.");
            if (detalles.GroupBy(d => d.IdProducto).Any(g => g.Count() > 1))
                throw new ArgumentException("No se puede repetir un producto en la venta.");
            return repository.RegistrarConfirmada(venta, detalles, idFormaPago, porcentajeDescuento,
                string.IsNullOrWhiteSpace(observaciones) ? null : observaciones.Trim());
        }

    }
}
