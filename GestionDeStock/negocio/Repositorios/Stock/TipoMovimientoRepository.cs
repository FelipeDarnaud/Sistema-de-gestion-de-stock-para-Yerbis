using dominio.Entidades.Stock;
using negocio.Acceso_a_datos;
using negocio.Repositorios.Base;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace negocio.Repositorios.Stock
{
    public class TipoMovimientoRepository : RepositorioLectura<TipoMovimiento>
    {
        protected override string ConsultaBase => "SELECT IdTipoMovimiento, Nombre, Descripcion FROM TiposMovimiento";
        protected override string ColumnaId => "IdTipoMovimiento";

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

        protected override TipoMovimiento Mapear(IDataRecord registro)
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
