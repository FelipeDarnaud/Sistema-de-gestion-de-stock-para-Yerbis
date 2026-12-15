using dominio.Entidades.Ingresos;
using negocio.Acceso_a_datos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace negocio.Repositorios.Ingresos
{
    public class IngresoMercaderiaRepository
    {
        public List<IngresoMercaderia> Listar()
        {
            List<IngresoMercaderia> lista =
                new List<IngresoMercaderia>();

            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    "SELECT IdIngreso, IdProveedor, IdUsuario, IdMovimiento, " +
                    "Fecha, NumeroComprobante, Observaciones, Estado " +
                    "FROM IngresosMercaderia ORDER BY Fecha DESC");

                datos.ejecutarLectura();

                while (datos.Lector.Read())
                {
                    lista.Add(MapearIngreso(datos.Lector));
                }
            }

            return lista;
        }

        public IngresoMercaderia ObtenerPorId(int id)
        {
            IngresoMercaderia ingreso = null;

            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    "SELECT IdIngreso, IdProveedor, IdUsuario, IdMovimiento, " +
                    "Fecha, NumeroComprobante, Observaciones, Estado " +
                    "FROM IngresosMercaderia WHERE IdIngreso = @Id");

                datos.setearParametro("@Id", id);
                datos.ejecutarLectura();

                if (datos.Lector.Read())
                {
                    ingreso = MapearIngreso(datos.Lector);
                }
            }

            return ingreso;
        }

        public int Agregar(IngresoMercaderia ingreso)
        {
            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    "INSERT INTO IngresosMercaderia " +
                    "(IdProveedor, IdUsuario, NumeroComprobante, Observaciones) " +
                    "OUTPUT INSERTED.IdIngreso " +
                    "VALUES (@IdProveedor, @IdUsuario, " +
                    "@NumeroComprobante, @Observaciones)");

                datos.setearParametro(
                    "@IdProveedor", ingreso.IdProveedor);

                datos.setearParametro(
                    "@IdUsuario", ingreso.IdUsuario);

                datos.setearParametro(
                    "@NumeroComprobante",
                    (object)ingreso.NumeroComprobante ?? DBNull.Value);

                datos.setearParametro(
                    "@Observaciones",
                    (object)ingreso.Observaciones ?? DBNull.Value);

                object resultado = datos.ejecutarEscalar();

                return Convert.ToInt32(resultado);
            }
        }

        public void Modificar(IngresoMercaderia ingreso)
        {
            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    "UPDATE IngresosMercaderia " +
                    "SET IdProveedor = @IdProveedor, " +
                    "NumeroComprobante = @NumeroComprobante, " +
                    "Observaciones = @Observaciones " +
                    "WHERE IdIngreso = @Id AND Estado = N'Pendiente'");

                datos.setearParametro(
                    "@IdProveedor", ingreso.IdProveedor);

                datos.setearParametro(
                    "@NumeroComprobante",
                    (object)ingreso.NumeroComprobante ?? DBNull.Value);

                datos.setearParametro(
                    "@Observaciones",
                    (object)ingreso.Observaciones ?? DBNull.Value);

                datos.setearParametro("@Id", ingreso.IdIngreso);

                datos.ejecutarAccion();
            }
        }

        private IngresoMercaderia MapearIngreso(IDataRecord registro)
        {
            IngresoMercaderia ingreso = new IngresoMercaderia();

            ingreso.IdIngreso =
                Convert.ToInt32(registro["IdIngreso"]);

            ingreso.IdProveedor =
                Convert.ToInt32(registro["IdProveedor"]);

            ingreso.IdUsuario =
                Convert.ToInt32(registro["IdUsuario"]);

            ingreso.IdMovimiento =
                registro["IdMovimiento"] == DBNull.Value
                    ? (int?)null
                    : Convert.ToInt32(registro["IdMovimiento"]);

            ingreso.Fecha =
                Convert.ToDateTime(registro["Fecha"]);

            ingreso.NumeroComprobante =
                registro["NumeroComprobante"] == DBNull.Value
                    ? null
                    : Convert.ToString(registro["NumeroComprobante"]);

            ingreso.Observaciones =
                registro["Observaciones"] == DBNull.Value
                    ? null
                    : Convert.ToString(registro["Observaciones"]);

            ingreso.Estado =
                Convert.ToString(registro["Estado"]);

            return ingreso;
        }

        public int RegistrarConfirmado(IngresoMercaderia ingreso, List<DetalleIngresoMercaderia> detalles)
        {
            var xml = new System.Xml.Linq.XElement("detalles", detalles.Select(d =>
                new System.Xml.Linq.XElement("d", new System.Xml.Linq.XAttribute("producto", d.IdProducto),
                    new System.Xml.Linq.XAttribute("cantidad", d.Cantidad), new System.Xml.Linq.XAttribute("costo", d.CostoUnitario))));
            return EjecutarConfirmacion(0, ingreso, xml.ToString());
        }

        public void Confirmar(int idIngreso)
        {
            EjecutarConfirmacion(idIngreso, null, "<detalles />");
        }

        private int EjecutarConfirmacion(int idIngreso, IngresoMercaderia ingreso, string detallesXml)
        {
            using (AccesoDatos datos = new AccesoDatos())
            {
                // Un único comando y una única conexión mantienen cabecera, detalles y stock
                // dentro de la misma transacción. Los bloqueos evitan perder entradas simultáneas.
                datos.setearConsulta(@"
SET XACT_ABORT ON;
BEGIN TRY
    BEGIN TRANSACTION;
    DECLARE @Filas TABLE (IdProducto INT PRIMARY KEY, Cantidad DECIMAL(18,3), Costo DECIMAL(18,2));
    DECLARE @Xml XML = CONVERT(XML, @Detalles);
    DECLARE @Movimiento INT, @Tipo INT, @CantidadProductos INT;
    SELECT @Tipo = IdTipoMovimiento FROM TiposMovimiento WHERE Nombre = N'Entrada';
    IF @Tipo IS NULL THROW 50001, N'No está configurado el tipo de movimiento Entrada.', 1;

    IF @Id = 0
    BEGIN
        INSERT INTO @Filas SELECT d.value('@producto','int'), d.value('@cantidad','decimal(18,3)'), d.value('@costo','decimal(18,2)')
        FROM @Xml.nodes('/detalles/d') AS x(d);
    END
    ELSE
    BEGIN
        IF NOT EXISTS (SELECT 1 FROM IngresosMercaderia WITH (UPDLOCK, HOLDLOCK) WHERE IdIngreso = @Id AND Estado = N'Pendiente')
            THROW 50002, N'El ingreso no existe o ya fue confirmado.', 1;
        SELECT @Proveedor = IdProveedor, @Usuario = IdUsuario, @Comprobante = NumeroComprobante, @Observaciones = Observaciones
        FROM IngresosMercaderia WHERE IdIngreso = @Id;
        INSERT INTO @Filas SELECT IdProducto, Cantidad, CostoUnitario FROM DetalleIngresoMercaderia WITH (UPDLOCK, HOLDLOCK) WHERE IdIngreso = @Id;
    END;
    IF NOT EXISTS (SELECT 1 FROM @Filas) THROW 50003, N'El ingreso no tiene productos.', 1;
    IF EXISTS (SELECT 1 FROM @Filas WHERE Cantidad <= 0 OR Costo < 0) THROW 50004, N'Las cantidades o costos no son válidos.', 1;
    IF NOT EXISTS (SELECT 1 FROM Proveedores WITH (HOLDLOCK) WHERE IdProveedor = @Proveedor AND Activo = 1)
        THROW 50005, N'El proveedor no existe o está inactivo.', 1;
    IF NOT EXISTS (SELECT 1 FROM Usuarios WITH (HOLDLOCK) WHERE IdUsuario = @Usuario AND Activo = 1)
        THROW 50006, N'El responsable no existe o está inactivo.', 1;
    SELECT @CantidadProductos = COUNT(*) FROM Productos p WITH (UPDLOCK, HOLDLOCK) JOIN @Filas d ON p.IdProducto = d.IdProducto WHERE p.Activo = 1;
    IF @CantidadProductos <> (SELECT COUNT(*) FROM @Filas) THROW 50007, N'Un producto ya no existe o está inactivo.', 1;

    IF @Id = 0
    BEGIN
        INSERT INTO IngresosMercaderia (IdProveedor, IdUsuario, NumeroComprobante, Observaciones, Estado)
        VALUES (@Proveedor, @Usuario, @Comprobante, @Observaciones, N'Pendiente');
        SET @Id = CONVERT(INT, SCOPE_IDENTITY());
        INSERT INTO DetalleIngresoMercaderia (IdIngreso, IdProducto, Cantidad, CostoUnitario)
        SELECT @Id, IdProducto, Cantidad, Costo FROM @Filas;
    END;
    INSERT INTO MovimientosStock (IdTipoMovimiento, IdUsuario, Motivo, Observaciones, Estado)
    VALUES (@Tipo, @Usuario, N'Ingreso de mercadería #' + CONVERT(NVARCHAR(20), @Id), @Observaciones, N'Confirmado');
    SET @Movimiento = CONVERT(INT, SCOPE_IDENTITY());
    INSERT INTO DetalleMovimientoStock (IdMovimiento, IdProducto, Cantidad, StockAnterior, StockPosterior)
    SELECT @Movimiento, p.IdProducto, d.Cantidad, p.StockActual, p.StockActual + d.Cantidad
    FROM Productos p JOIN @Filas d ON p.IdProducto = d.IdProducto;
    UPDATE p SET StockActual = p.StockActual + d.Cantidad FROM Productos p JOIN @Filas d ON p.IdProducto = d.IdProducto;
    UPDATE IngresosMercaderia SET Estado = N'Confirmado', IdMovimiento = @Movimiento WHERE IdIngreso = @Id;
    COMMIT TRANSACTION;
    SELECT @Id;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;");
                datos.setearParametro("@Id", idIngreso);
                datos.setearParametro("@Proveedor", ingreso == null ? 0 : ingreso.IdProveedor);
                datos.setearParametro("@Usuario", ingreso == null ? 0 : ingreso.IdUsuario);
                datos.setearParametro("@Comprobante", ingreso == null ? null : ingreso.NumeroComprobante);
                datos.setearParametro("@Observaciones", ingreso == null ? null : ingreso.Observaciones);
                datos.setearParametro("@Detalles", detallesXml);
                return Convert.ToInt32(datos.ejecutarEscalar());
            }
        }

    }
}
