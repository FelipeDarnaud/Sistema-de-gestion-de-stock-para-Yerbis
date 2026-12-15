using dominio.Entidades.Productos;
using negocio.Repositorios.Productos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace negocio.Servicios.Productos
{
    public class ProductoService
    {
        private readonly ProductoRepository repository;
        private readonly CategoriaRepository categoriaRepository;

        public ProductoService()
        {
            repository = new ProductoRepository();
            categoriaRepository = new CategoriaRepository();
        }

        public List<Producto> Listar()
        {
            return repository.Listar();
        }

        public Producto ObtenerPorId(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El ID del producto debe ser válido.");

            return repository.ObtenerPorId(id);
        }

        public int Agregar(Producto producto)
        {
            ValidarProducto(producto);
            producto.Codigo = producto.Codigo.Trim();
            producto.Nombre = producto.Nombre.Trim();

            if (producto.Descripcion != null)
                producto.Descripcion = producto.Descripcion.Trim();

            return repository.Agregar(producto);
        }

        public void Modificar(Producto producto)
        {
            if (producto == null)
                throw new ArgumentNullException("producto");

            if (producto.IdProducto <= 0)
                throw new ArgumentException("El ID del producto debe ser válido.");

            ValidarProducto(producto);

            producto.Codigo = producto.Codigo.Trim();
            producto.Nombre = producto.Nombre.Trim();

            if (producto.Descripcion != null)
                producto.Descripcion = producto.Descripcion.Trim();

            repository.Modificar(producto);
        }

        public void Desactivar(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El ID del producto debe ser válido.");

            repository.Desactivar(id);
        }

        public string ObtenerProximoCodigo()
        {
            return repository.ObtenerProximoCodigo();
        }

        public string AgregarConCodigoCorrelativo(Producto producto)
        {
            ValidarProducto(producto, validarCodigo: false);
            producto.Nombre = producto.Nombre.Trim();
            producto.Descripcion = producto.Descripcion?.Trim();
            return repository.AgregarConCodigoCorrelativo(producto);
        }

        public void Activar(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El ID del producto debe ser válido.");
            if (!repository.Activar(id))
                throw new InvalidOperationException("El producto ya no existe.");
        }

        private void ValidarProducto(Producto producto, bool validarCodigo = true)
        {
            if (producto == null)
                throw new ArgumentNullException("producto");

            if (producto.IdCategoria <= 0)
                throw new ArgumentException("Debe seleccionar una categoría válida.");

            var categoria = categoriaRepository.ObtenerPorId(producto.IdCategoria);

            if (categoria == null || !categoria.Activo)
                throw new ArgumentException("La categoría seleccionada no existe o está inactiva.");

            if (validarCodigo && string.IsNullOrWhiteSpace(producto.Codigo))
                throw new ArgumentException("El código del producto es obligatorio.");

            if (validarCodigo && producto.Codigo.Trim().Length > 50)
                throw new ArgumentException("El código no puede superar los 50 caracteres.");

            if (string.IsNullOrWhiteSpace(producto.Nombre))
                throw new ArgumentException("El nombre del producto es obligatorio.");

            if (producto.Nombre.Trim().Length > 150)
                throw new ArgumentException("El nombre no puede superar los 150 caracteres.");

            if (producto.Descripcion != null && producto.Descripcion.Length > 500)
                throw new ArgumentException("La descripción no puede superar los 500 caracteres.");

            if (producto.PrecioVentaActual < 0)
                throw new ArgumentException("El precio de venta no puede ser negativo.");

            if (producto.CostoActual < 0)
                throw new ArgumentException("El costo no puede ser negativo.");

            if (producto.StockMinimo < 0)
                throw new ArgumentException("El stock mínimo no puede ser negativo.");
        }
    }
}
