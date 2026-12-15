using dominio.Entidades.Productos;
using negocio.Acceso_a_datos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace negocio.Repositorios.Productos
{
    public class ProductoRepository
    {
        public List<Producto> Listar()
        {
            List<Producto> lista = new List<Producto>();

            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    @"SELECT IdProducto, IdCategoria, Codigo, Nombre,
                             Descripcion, PrecioVentaActual, CostoActual,
                             StockActual, StockMinimo, Activo, FechaCreacion
                      FROM Productos
                      ORDER BY Nombre"
                );

                datos.ejecutarLectura();

                while (datos.Lector.Read())
                {
                    lista.Add(MapearProducto(datos));
                }
            }

            return lista;
        }

        public Producto ObtenerPorId(int id)
        {
            Producto producto = null;

            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    @"SELECT IdProducto, IdCategoria, Codigo, Nombre,
                             Descripcion, PrecioVentaActual, CostoActual,
                             StockActual, StockMinimo, Activo, FechaCreacion
                      FROM Productos
                      WHERE IdProducto = @IdProducto"
                );

                datos.setearParametro("@IdProducto", id);
                datos.ejecutarLectura();

                if (datos.Lector.Read())
                {
                    producto = MapearProducto(datos);
                }
            }

            return producto;
        }

        public int Agregar(Producto producto)
        {
            int idGenerado;

            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    @"INSERT INTO Productos
                      (
                          IdCategoria,
                          Codigo,
                          Nombre,
                          Descripcion,
                          PrecioVentaActual,
                          CostoActual,
                          StockMinimo
                      )
                      OUTPUT INSERTED.IdProducto
                      VALUES
                      (
                          @IdCategoria,
                          @Codigo,
                          @Nombre,
                          @Descripcion,
                          @PrecioVentaActual,
                          @CostoActual,
                          @StockMinimo
                      )"
                );

                datos.setearParametro("@IdCategoria", producto.IdCategoria);
                datos.setearParametro("@Codigo", producto.Codigo);
                datos.setearParametro("@Nombre", producto.Nombre);
                datos.setearParametro("@Descripcion", producto.Descripcion);
                datos.setearParametro("@PrecioVentaActual", producto.PrecioVentaActual);
                datos.setearParametro("@CostoActual", producto.CostoActual);
                datos.setearParametro("@StockMinimo", producto.StockMinimo);

                idGenerado = Convert.ToInt32(datos.ejecutarEscalar());
            }

            return idGenerado;
        }

        // Incluye inactivos y descarta códigos ajenos a la serie Y.
        private const string SiguienteCodigoSql = @"
            SELECT N'Y' + CASE WHEN LEN(n.Numero) < 3
                THEN RIGHT(N'000' + n.Numero, 3) ELSE n.Numero END
            FROM (
                SELECT CONVERT(nvarchar(20), COALESCE(MAX(
                    TRY_CONVERT(int, SUBSTRING(Codigo, 2, 49))), 0) + CONVERT(bigint, 1)) AS Numero
                FROM Productos {0}
                WHERE LEFT(Codigo, 1) = N'Y' AND LEN(Codigo) > 1
                    AND SUBSTRING(Codigo, 2, 49) COLLATE Latin1_General_100_BIN2 NOT LIKE N'%[^0-9]%'
            ) AS n";

        public string ObtenerProximoCodigo()
        {
            using (var datos = new AccesoDatos())
            {
                datos.setearConsulta(string.Format(SiguienteCodigoSql, ""));
                return Convert.ToString(datos.ejecutarEscalar());
            }
        }

        public string AgregarConCodigoCorrelativo(Producto producto)
        {
            using (var datos = new AccesoDatos())
            {
                // El bloqueo se mantiene durante todo el INSERT, incluida la lectura del máximo.
                datos.setearConsulta(@"
                    INSERT INTO Productos (IdCategoria, Codigo, Nombre, Descripcion,
                        PrecioVentaActual, CostoActual, StockMinimo)
                    OUTPUT INSERTED.Codigo
                    SELECT @IdCategoria, secuencia.Codigo, @Nombre, @Descripcion,
                        @PrecioVentaActual, @CostoActual, @StockMinimo
                    FROM (" + string.Format(SiguienteCodigoSql, "WITH (UPDLOCK, HOLDLOCK)")
                    + ") AS secuencia(Codigo)");

                datos.setearParametro("@IdCategoria", producto.IdCategoria);
                datos.setearParametro("@Nombre", producto.Nombre);
                datos.setearParametro("@Descripcion", producto.Descripcion);
                datos.setearParametro("@PrecioVentaActual", producto.PrecioVentaActual);
                datos.setearParametro("@CostoActual", producto.CostoActual);
                datos.setearParametro("@StockMinimo", producto.StockMinimo);
                return Convert.ToString(datos.ejecutarEscalar());
            }
        }

        public bool Modificar(Producto producto)
        {
            int filasAfectadas;

            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    @"UPDATE Productos
                      SET IdCategoria = @IdCategoria,
                          Codigo = @Codigo,
                          Nombre = @Nombre,
                          Descripcion = @Descripcion,
                          PrecioVentaActual = @PrecioVentaActual,
                          CostoActual = @CostoActual,
                          StockMinimo = @StockMinimo
                      WHERE IdProducto = @IdProducto"
                );

                datos.setearParametro("@IdProducto", producto.IdProducto);
                datos.setearParametro("@IdCategoria", producto.IdCategoria);
                datos.setearParametro("@Codigo", producto.Codigo);
                datos.setearParametro("@Nombre", producto.Nombre);
                datos.setearParametro("@Descripcion", producto.Descripcion);
                datos.setearParametro("@PrecioVentaActual", producto.PrecioVentaActual);
                datos.setearParametro("@CostoActual", producto.CostoActual);
                datos.setearParametro("@StockMinimo", producto.StockMinimo);

                filasAfectadas = datos.ejecutarAccion();
            }

            return filasAfectadas > 0;
        }

        public bool Desactivar(int id)
        {
            int filasAfectadas;

            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    @"UPDATE Productos
                      SET Activo = 0
                      WHERE IdProducto = @IdProducto"
                );

                datos.setearParametro("@IdProducto", id);

                filasAfectadas = datos.ejecutarAccion();
            }

            return filasAfectadas > 0;
        }

        public bool Activar(int id)
        {
            using (var datos = new AccesoDatos())
            {
                datos.setearConsulta("UPDATE Productos SET Activo = 1 WHERE IdProducto = @IdProducto");
                datos.setearParametro("@IdProducto", id);
                return datos.ejecutarAccion() > 0;
            }
        }

        private Producto MapearProducto(AccesoDatos datos)
        {
            Producto producto = new Producto();

            producto.IdProducto = (int)datos.Lector["IdProducto"];
            producto.IdCategoria = (int)datos.Lector["IdCategoria"];
            producto.Codigo = datos.Lector["Codigo"].ToString();
            producto.Nombre = datos.Lector["Nombre"].ToString();

            producto.Descripcion =
                datos.Lector["Descripcion"] == DBNull.Value
                ? null
                : datos.Lector["Descripcion"].ToString();

            producto.PrecioVentaActual =
                (decimal)datos.Lector["PrecioVentaActual"];

            producto.CostoActual =
                (decimal)datos.Lector["CostoActual"];

            producto.StockActual =
                (decimal)datos.Lector["StockActual"];

            producto.StockMinimo =
                (decimal)datos.Lector["StockMinimo"];

            producto.Activo =
                (bool)datos.Lector["Activo"];

            producto.FechaCreacion =
                (DateTime)datos.Lector["FechaCreacion"];

            return producto;
        }
    }
}
