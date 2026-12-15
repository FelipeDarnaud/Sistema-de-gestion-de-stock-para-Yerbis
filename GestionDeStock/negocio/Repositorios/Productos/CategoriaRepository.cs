using dominio.Entidades.Productos;
using negocio.Acceso_a_datos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace negocio.Repositorios.Productos
{
    public class CategoriaRepository
    {
        // Listar todas las categorías
        public List<Categoria> Listar()
        {
            List<Categoria> lista = new List<Categoria>();

            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    @"SELECT IdCategoria, Nombre, Descripcion, Activo
                      FROM Categorias
                      ORDER BY Nombre"
                );

                datos.ejecutarLectura();

                while (datos.Lector.Read())
                {
                    Categoria categoria = new Categoria();

                    categoria.IdCategoria =
                        (int)datos.Lector["IdCategoria"];

                    categoria.Nombre =
                        datos.Lector["Nombre"].ToString();

                    categoria.Descripcion =
                        datos.Lector["Descripcion"] == DBNull.Value
                        ? null
                        : datos.Lector["Descripcion"].ToString();

                    categoria.Activo =
                        (bool)datos.Lector["Activo"];

                    lista.Add(categoria);
                }
            }

            return lista;
        }

        // Buscar categoría por ID
        public Categoria ObtenerPorId(int id)
        {
            Categoria categoria = null;

            using (AccesoDatos datos =
                new AccesoDatos())
            {
                datos.setearConsulta(
                    @"SELECT IdCategoria, Nombre, Descripcion, Activo
                      FROM Categorias
                      WHERE IdCategoria = @IdCategoria"
                );

                datos.setearParametro("@IdCategoria", id);

                datos.ejecutarLectura();

                if (datos.Lector.Read())
                {
                    categoria = new Categoria();

                    categoria.IdCategoria =
                        (int)datos.Lector["IdCategoria"];

                    categoria.Nombre =
                        datos.Lector["Nombre"].ToString();

                    categoria.Descripcion =
                        datos.Lector["Descripcion"] == DBNull.Value
                        ? null
                        : datos.Lector["Descripcion"].ToString();

                    categoria.Activo =
                        (bool)datos.Lector["Activo"];
                }
            }

            return categoria;
        }

        // Registrar categoría
        public int Agregar(Categoria categoria)
        {
            int idGenerado;

            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    @"INSERT INTO Categorias (Nombre, Descripcion)
                      OUTPUT INSERTED.IdCategoria
                      VALUES (@Nombre, @Descripcion)"
                );

                datos.setearParametro("@Nombre", categoria.Nombre);
                datos.setearParametro("@Descripcion", categoria.Descripcion);

                idGenerado = Convert.ToInt32(datos.ejecutarEscalar());
            }

            return idGenerado;
        }

        // Modificar categoría
        public bool Modificar(Categoria categoria)
        {
            int filasAfectadas;

            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    @"UPDATE Categorias
                      SET Nombre = @Nombre,
                          Descripcion = @Descripcion
                      WHERE IdCategoria = @IdCategoria"
                );

                datos.setearParametro("@IdCategoria", categoria.IdCategoria);
                datos.setearParametro("@Nombre", categoria.Nombre);
                datos.setearParametro("@Descripcion", categoria.Descripcion);

                filasAfectadas = datos.ejecutarAccion();
            }

            return filasAfectadas > 0;
        }

        // Desactivar categoría
        public bool Desactivar(int id)
        {
            int filasAfectadas;

            using (AccesoDatos datos =
                new AccesoDatos())
            {
                datos.setearConsulta(
                    @"UPDATE Categorias
                      SET Activo = 0
                      WHERE IdCategoria = @IdCategoria"
                );

                datos.setearParametro("@IdCategoria", id);

                filasAfectadas = datos.ejecutarAccion();
            }

            return filasAfectadas > 0;
        }
    }
}
