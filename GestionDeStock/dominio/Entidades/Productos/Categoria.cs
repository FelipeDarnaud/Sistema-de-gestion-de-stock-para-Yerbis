using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dominio.Entidades.Productos
{
    public class Categoria
    {
        public int IdCategoria { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public bool Activo { get; set; }

        // Relaciones
        public List<Producto> Productos { get; set; }

        public Categoria()
        {
            Nombre = string.Empty;
            Descripcion = null;
            Activo = true;
            Productos = new List<Producto>();
        }

        public Categoria(int idCategoria, string nombre,
            string descripcion, bool activo)
        {
            IdCategoria = idCategoria;
            Nombre = nombre;
            Descripcion = descripcion;
            Activo = activo;
            Productos = new List<Producto>();
        }

        // Constructor para una categoría nueva
        public Categoria(string nombre, string descripcion)
        {
            Nombre = nombre;
            Descripcion = descripcion;
            Activo = true;
            Productos = new List<Producto>();
        }
    }
}
