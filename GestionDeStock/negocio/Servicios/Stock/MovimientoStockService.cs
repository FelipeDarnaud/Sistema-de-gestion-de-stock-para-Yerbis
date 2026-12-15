using dominio.Entidades.Stock;
using negocio.Repositorios.Seguridad;
using negocio.Repositorios.Stock;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace negocio.Servicios.Stock
{
    public class MovimientoStockService
    {
        private readonly MovimientoStockRepository repository;
        private readonly TipoMovimientoRepository tipoMovimientoRepository;
        private readonly UsuarioRepository usuarioRepository;

        public MovimientoStockService()
        {
            repository = new MovimientoStockRepository();
            tipoMovimientoRepository = new TipoMovimientoRepository();
            usuarioRepository = new UsuarioRepository();
        }

        public List<MovimientoStock> Listar()
        {
            return repository.Listar();
        }

        public MovimientoStock ObtenerPorId(int id)
        {
            if (id <= 0)
                throw new ArgumentException(
                    "El identificador debe ser mayor a cero.");

            return repository.ObtenerPorId(id);
        }

        public int Agregar(MovimientoStock movimiento)
        {
            Validar(movimiento);

            if (tipoMovimientoRepository.ObtenerPorId(
                movimiento.IdTipoMovimiento) == null)
            {
                throw new InvalidOperationException(
                    "El tipo de movimiento seleccionado no existe.");
            }

            var usuario = usuarioRepository.ObtenerPorId(
                movimiento.IdUsuario);

            if (usuario == null || !usuario.Activo)
            {
                throw new InvalidOperationException(
                    "El usuario responsable no existe o está inactivo.");
            }

            movimiento.Motivo = movimiento.Motivo.Trim();

            if (string.IsNullOrWhiteSpace(movimiento.Observaciones))
                movimiento.Observaciones = null;
            else
                movimiento.Observaciones =
                    movimiento.Observaciones.Trim();

            return repository.Agregar(movimiento);
        }

        private void Validar(MovimientoStock movimiento)
        {
            if (movimiento == null)
                throw new ArgumentNullException("movimiento");

            if (movimiento.IdTipoMovimiento <= 0)
                throw new ArgumentException(
                    "Debe seleccionar un tipo de movimiento válido.");

            if (movimiento.IdUsuario <= 0)
                throw new ArgumentException(
                    "Debe indicar un usuario responsable válido.");

            if (string.IsNullOrWhiteSpace(movimiento.Motivo))
                throw new ArgumentException(
                    "El motivo del movimiento es obligatorio.");

            if (movimiento.Motivo.Trim().Length > 200)
                throw new ArgumentException(
                    "El motivo no puede superar los 200 caracteres.");

            if (movimiento.Observaciones != null &&
                movimiento.Observaciones.Trim().Length > 500)
                throw new ArgumentException(
                    "Las observaciones no pueden superar los 500 caracteres.");
        }

        public int RegistrarAjuste(int idUsuario, bool descontar, string motivo, List<DetalleMovimientoStock> detalles)
        {
            var usuario = usuarioRepository.ObtenerPorId(idUsuario);
            if (usuario == null || !usuario.Activo)
                throw new ArgumentException("Seleccioná un responsable activo.");
            if (string.IsNullOrWhiteSpace(motivo) || motivo.Trim().Length > 200)
                throw new ArgumentException("Indicá el motivo del ajuste, de hasta 200 caracteres.");
            if (detalles == null || detalles.Count == 0)
                throw new ArgumentException("Agregá al menos un producto al ajuste.");
            if (detalles.Any(d => d == null || d.IdProducto <= 0 || d.Cantidad <= 0 || d.Cantidad >= 1000000000000000m || decimal.Round(d.Cantidad, 3) != d.Cantidad))
                throw new ArgumentException("Las cantidades deben ser positivas y tener hasta tres decimales.");
            if (detalles.GroupBy(d => d.IdProducto).Any(g => g.Count() > 1))
                throw new ArgumentException("No se puede repetir un producto en el ajuste.");
            return repository.RegistrarAjuste(idUsuario, descontar, motivo.Trim(), detalles);
        }

    }
}
