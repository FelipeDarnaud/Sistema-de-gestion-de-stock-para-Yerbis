using dominio.Entidades.Productos;
using negocio.Repositorios.Productos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace negocio.Servicios.Productos
{
    public class CategoriaService
    {
        private readonly CategoriaRepository repositorio;

        public CategoriaService()
        {
            repositorio = new CategoriaRepository();
        }

        public List<Categoria> Listar()
        {
            return repositorio.Listar();
        }

        public Categoria ObtenerPorId(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException(
                    "El identificador de la categoría no es válido."
                );
            }

            return repositorio.ObtenerPorId(id);
        }

        public int Agregar(Categoria categoria)
        {
            ValidarCategoria(categoria);

            categoria.Nombre = categoria.Nombre.Trim();

            if (categoria.Descripcion != null)
            {
                categoria.Descripcion = categoria.Descripcion.Trim();
            }

            return repositorio.Agregar(categoria);
        }

        public bool Modificar(Categoria categoria)
        {
            if (categoria == null)
            {
                throw new ArgumentNullException(
                    "categoria",
                    "La categoría no puede ser nula."
                );
            }

            if (categoria.IdCategoria <= 0)
            {
                throw new ArgumentException(
                    "El identificador de la categoría no es válido."
                );
            }

            ValidarCategoria(categoria);

            categoria.Nombre = categoria.Nombre.Trim();

            if (categoria.Descripcion != null)
            {
                categoria.Descripcion = categoria.Descripcion.Trim();
            }

            return repositorio.Modificar(categoria);
        }

        public bool Desactivar(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException(
                    "El identificador de la categoría no es válido."
                );
            }

            return repositorio.Desactivar(id);
        }

        private void ValidarCategoria(Categoria categoria)
        {
            if (categoria == null)
            {
                throw new ArgumentNullException(
                    "categoria",
                    "La categoría no puede ser nula."
                );
            }

            if (string.IsNullOrWhiteSpace(categoria.Nombre))
            {
                throw new ArgumentException(
                    "El nombre de la categoría es obligatorio."
                );
            }

            if (categoria.Nombre.Trim().Length > 100)
            {
                throw new ArgumentException(
                    "El nombre no puede superar los 100 caracteres."
                );
            }

            if (categoria.Descripcion != null &&
                categoria.Descripcion.Length > 250)
            {
                throw new ArgumentException(
                    "La descripción no puede superar los 250 caracteres."
                );
            }
        }
    }
}
