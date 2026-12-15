using dominio.Entidades.Stock;
using negocio.Repositorios.Stock;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace negocio.Servicios.Stock
{
    public class TipoMovimientoService
    {
        private readonly TipoMovimientoRepository repository;

        public TipoMovimientoService()
        {
            repository = new TipoMovimientoRepository();
        }

        public List<TipoMovimiento> Listar()
        {
            return repository.Listar();
        }

        public TipoMovimiento ObtenerPorId(int id)
        {
            if (id <= 0)
                throw new ArgumentException(
                    "El identificador debe ser mayor a cero.");

            return repository.ObtenerPorId(id);
        }

        public int Agregar(TipoMovimiento tipo)
        {
            Validar(tipo);

            tipo.Nombre = tipo.Nombre.Trim();

            if (tipo.Descripcion != null)
                tipo.Descripcion = NormalizarTexto(tipo.Descripcion);

            return repository.Agregar(tipo);
        }

        public void Modificar(TipoMovimiento tipo)
        {
            Validar(tipo);

            if (tipo.IdTipoMovimiento <= 0)
                throw new ArgumentException(
                    "El identificador del tipo de movimiento no es válido.");

            TipoMovimiento existente =
                repository.ObtenerPorId(tipo.IdTipoMovimiento);

            if (existente == null)
                throw new InvalidOperationException(
                    "No existe el tipo de movimiento que desea modificar.");

            tipo.Nombre = tipo.Nombre.Trim();

            if (tipo.Descripcion != null)
                tipo.Descripcion = NormalizarTexto(tipo.Descripcion);

            repository.Modificar(tipo);
        }

        private void Validar(TipoMovimiento tipo)
        {
            if (tipo == null)
                throw new ArgumentNullException("tipo");

            if (string.IsNullOrWhiteSpace(tipo.Nombre))
                throw new ArgumentException(
                    "El nombre del tipo de movimiento es obligatorio.");

            if (tipo.Nombre.Trim().Length > 60)
                throw new ArgumentException(
                    "El nombre no puede superar los 60 caracteres.");

            if (tipo.Descripcion != null &&
                tipo.Descripcion.Trim().Length > 250)
                throw new ArgumentException(
                    "La descripción no puede superar los 250 caracteres.");
        }

        private string NormalizarTexto(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
                return null;

            return texto.Trim();
        }

    }
}
