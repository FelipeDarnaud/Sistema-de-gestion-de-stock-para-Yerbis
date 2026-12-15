using dominio.Entidades.Stock;
using negocio.Acceso_a_datos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace negocio.Repositorios.Stock
{
    public class TipoMovimientoRepository
    {
        public List<TipoMovimiento> Listar()
        {
            List<TipoMovimiento> lista = new List<TipoMovimiento>();

            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    "SELECT IdTipoMovimiento, Nombre, Descripcion " +
                    "FROM TiposMovimiento ORDER BY Nombre");

                datos.ejecutarLectura();

                while (datos.Lector.Read())
                {
                    lista.Add(MapearTipoMovimiento(datos.Lector));
                }
            }

            return lista;
        }

        public TipoMovimiento ObtenerPorId(int id)
        {
            TipoMovimiento tipo = null;

            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    "SELECT IdTipoMovimiento, Nombre, Descripcion " +
                    "FROM TiposMovimiento WHERE IdTipoMovimiento = @Id");

                datos.setearParametro("@Id", id);
                datos.ejecutarLectura();

                if (datos.Lector.Read())
                {
                    tipo = MapearTipoMovimiento(datos.Lector);
                }
            }

            return tipo;
        }

        public int Agregar(TipoMovimiento tipo)
        {
            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    "INSERT INTO TiposMovimiento (Nombre, Descripcion) " +
                    "OUTPUT INSERTED.IdTipoMovimiento " +
                    "VALUES (@Nombre, @Descripcion)");

                datos.setearParametro("@Nombre", tipo.Nombre);
                datos.setearParametro("@Descripcion",
                    (object)tipo.Descripcion ?? DBNull.Value);

                object resultado = datos.ejecutarEscalar();

                return Convert.ToInt32(resultado);
            }
        }

        public void Modificar(TipoMovimiento tipo)
        {
            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    "UPDATE TiposMovimiento " +
                    "SET Nombre = @Nombre, Descripcion = @Descripcion " +
                    "WHERE IdTipoMovimiento = @Id");

                datos.setearParametro("@Nombre", tipo.Nombre);
                datos.setearParametro("@Descripcion",
                    (object)tipo.Descripcion ?? DBNull.Value);
                datos.setearParametro("@Id", tipo.IdTipoMovimiento);

                datos.ejecutarAccion();
            }
        }

        private TipoMovimiento MapearTipoMovimiento(IDataRecord registro)
        {
            TipoMovimiento tipo = new TipoMovimiento();

            tipo.IdTipoMovimiento = Convert.ToInt32(
                registro["IdTipoMovimiento"]);

            tipo.Nombre = Convert.ToString(registro["Nombre"]);

            tipo.Descripcion = registro["Descripcion"] == DBNull.Value
                ? null
                : Convert.ToString(registro["Descripcion"]);

            return tipo;
        }
    }
}
