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
    public class MovimientoStockRepository
    {
        public IReadOnlyList<StockProyectadoProducto> ObtenerStockProyectado()
        {
            var filas = new List<StockProyectadoProducto>();
            using (var datos = new AccesoDatos())
            {
                datos.setearConsulta(@"
WITH EnCamino AS (
    SELECT d.IdProducto, SUM(d.Cantidad) Cantidad
    FROM dbo.DetalleIngresoMercaderia d
    JOIN dbo.IngresosMercaderia i ON i.IdIngreso=d.IdIngreso
    WHERE i.Estado=N'Pendiente'
    GROUP BY d.IdProducto
), PorArmar AS (
    SELECT d.IdProducto, SUM(d.Cantidad) Cantidad
    FROM dbo.DetalleVentas d
    JOIN dbo.Ventas v ON v.IdVenta=d.IdVenta
    JOIN dbo.PedidosVenta p ON p.IdVenta=v.IdVenta
    WHERE p.Etapa=0 AND v.Estado=N'Pendiente'
    GROUP BY d.IdProducto
)
SELECT p.Codigo,p.Nombre,p.StockActual,p.Activo,COALESCE(e.Cantidad,0),COALESCE(a.Cantidad,0)
FROM dbo.Productos p
LEFT JOIN EnCamino e ON e.IdProducto=p.IdProducto
LEFT JOIN PorArmar a ON a.IdProducto=p.IdProducto
WHERE p.Activo=1 OR e.IdProducto IS NOT NULL OR a.IdProducto IS NOT NULL;");
                datos.ejecutarLectura();
                var r = datos.Lector;
                while (r.Read())
                    filas.Add(new StockProyectadoProducto {
                        Codigo = r.GetString(0), Nombre = r.GetString(1), Actual = r.GetDecimal(2),
                        Activo = r.GetBoolean(3), EnCamino = r.GetDecimal(4), PorArmar = r.GetDecimal(5)
                    });
            }
            return filas;
        }

        public List<MovimientoStock> Listar()
        {
            List<MovimientoStock> lista = new List<MovimientoStock>();

            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    "SELECT IdMovimiento, IdTipoMovimiento, IdUsuario, " +
                    "Fecha, Motivo, Observaciones, Estado " +
                    "FROM MovimientosStock ORDER BY Fecha DESC");

                datos.ejecutarLectura();

                while (datos.Lector.Read())
                {
                    lista.Add(MapearMovimiento(datos.Lector));
                }
            }

            return lista;
        }

        public MovimientoStock ObtenerPorId(int id)
        {
            MovimientoStock movimiento = null;

            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    "SELECT IdMovimiento, IdTipoMovimiento, IdUsuario, " +
                    "Fecha, Motivo, Observaciones, Estado " +
                    "FROM MovimientosStock WHERE IdMovimiento = @Id");

                datos.setearParametro("@Id", id);
                datos.ejecutarLectura();

                if (datos.Lector.Read())
                {
                    movimiento = MapearMovimiento(datos.Lector);
                }
            }

            return movimiento;
        }

        public int Agregar(MovimientoStock movimiento)
        {
            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    "INSERT INTO MovimientosStock " +
                    "(IdTipoMovimiento, IdUsuario, Motivo, Observaciones, Estado) " +
                    "OUTPUT INSERTED.IdMovimiento " +
                    "VALUES (@IdTipoMovimiento, @IdUsuario, @Motivo, " +
                    "@Observaciones, @Estado)");

                datos.setearParametro(
                    "@IdTipoMovimiento", movimiento.IdTipoMovimiento);

                datos.setearParametro("@IdUsuario", movimiento.IdUsuario);
                datos.setearParametro("@Motivo", movimiento.Motivo);

                datos.setearParametro(
                    "@Observaciones",
                    (object)movimiento.Observaciones ?? DBNull.Value);

                datos.setearParametro("@Estado", "Pendiente");

                object resultado = datos.ejecutarEscalar();

                return Convert.ToInt32(resultado);
            }
        }

        private MovimientoStock MapearMovimiento(IDataRecord registro)
        {
            MovimientoStock movimiento = new MovimientoStock();

            movimiento.IdMovimiento =
                Convert.ToInt32(registro["IdMovimiento"]);

            movimiento.IdTipoMovimiento =
                Convert.ToInt32(registro["IdTipoMovimiento"]);

            movimiento.IdUsuario =
                Convert.ToInt32(registro["IdUsuario"]);

            movimiento.Fecha =
                Convert.ToDateTime(registro["Fecha"]);

            movimiento.Motivo =
                Convert.ToString(registro["Motivo"]);

            movimiento.Observaciones =
                registro["Observaciones"] == DBNull.Value
                    ? null
                    : Convert.ToString(registro["Observaciones"]);

            movimiento.Estado =
                Convert.ToString(registro["Estado"]);

            return movimiento;
        }

        public int RegistrarAjuste(int idUsuario, bool descontar, string motivo, List<DetalleMovimientoStock> detalles)
        {
            var xml = new System.Xml.Linq.XElement("detalles", detalles.Select(d =>
                new System.Xml.Linq.XElement("d", new System.Xml.Linq.XAttribute("producto", d.IdProducto),
                    new System.Xml.Linq.XAttribute("cantidad", d.Cantidad))));
            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(@"
SET XACT_ABORT ON;
BEGIN TRY
    BEGIN TRANSACTION;
    DECLARE @Filas TABLE (IdProducto INT PRIMARY KEY, Cantidad DECIMAL(18,3));
    DECLARE @Xml XML = CONVERT(XML, @Detalles), @Id INT, @Tipo INT, @CantidadProductos INT;
    SELECT @Tipo = IdTipoMovimiento FROM TiposMovimiento WHERE Nombre = CASE WHEN @Descontar = 1 THEN N'Salida sin cargo' ELSE N'Entrada' END;
    IF @Tipo IS NULL THROW 50010, N'No está configurado el tipo de movimiento para este ajuste.', 1;
    IF NOT EXISTS (SELECT 1 FROM Usuarios WITH (HOLDLOCK) WHERE IdUsuario = @Usuario AND Activo = 1)
        THROW 50011, N'El responsable no existe o está inactivo.', 1;
    INSERT INTO @Filas SELECT d.value('@producto','int'), d.value('@cantidad','decimal(18,3)') FROM @Xml.nodes('/detalles/d') AS x(d);
    IF NOT EXISTS (SELECT 1 FROM @Filas) OR EXISTS (SELECT 1 FROM @Filas WHERE Cantidad <= 0)
        THROW 50012, N'Indicá productos con cantidades positivas.', 1;
    SELECT @CantidadProductos = COUNT(*) FROM Productos p WITH (UPDLOCK, HOLDLOCK) JOIN @Filas d ON p.IdProducto = d.IdProducto WHERE p.Activo = 1;
    IF @CantidadProductos <> (SELECT COUNT(*) FROM @Filas) THROW 50013, N'Un producto no existe o está inactivo.', 1;
    IF @Descontar = 1 AND EXISTS (SELECT 1 FROM Productos p JOIN @Filas d ON p.IdProducto = d.IdProducto WHERE p.StockActual < d.Cantidad)
        THROW 50014, N'El stock disponible no alcanza para descontar la cantidad solicitada.', 1;
    INSERT INTO MovimientosStock (IdTipoMovimiento, IdUsuario, Motivo, Observaciones, Estado)
    VALUES (@Tipo, @Usuario, @Motivo, CASE WHEN @Descontar = 1 THEN N'Ajuste negativo de inventario' ELSE N'Ajuste positivo de inventario' END, N'Confirmado');
    SET @Id = CONVERT(INT, SCOPE_IDENTITY());
    INSERT INTO DetalleMovimientoStock (IdMovimiento, IdProducto, Cantidad, StockAnterior, StockPosterior)
    SELECT @Id, p.IdProducto, d.Cantidad, p.StockActual, p.StockActual + CASE WHEN @Descontar = 1 THEN -d.Cantidad ELSE d.Cantidad END
    FROM Productos p JOIN @Filas d ON p.IdProducto = d.IdProducto;
    UPDATE p SET StockActual = p.StockActual + CASE WHEN @Descontar = 1 THEN -d.Cantidad ELSE d.Cantidad END
    FROM Productos p JOIN @Filas d ON p.IdProducto = d.IdProducto;
    COMMIT TRANSACTION;
    SELECT @Id;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;");
                datos.setearParametro("@Usuario", idUsuario);
                datos.setearParametro("@Descontar", descontar);
                datos.setearParametro("@Motivo", motivo);
                datos.setearParametro("@Detalles", xml.ToString());
                return Convert.ToInt32(datos.ejecutarEscalar());
            }
        }

    }

    public sealed class StockProyectadoProducto
    {
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public decimal Actual { get; set; }
        public bool Activo { get; set; }
        public decimal EnCamino { get; set; }
        public decimal PorArmar { get; set; }
        public decimal Virtual => Actual + EnCamino - PorArmar;
    }
}
