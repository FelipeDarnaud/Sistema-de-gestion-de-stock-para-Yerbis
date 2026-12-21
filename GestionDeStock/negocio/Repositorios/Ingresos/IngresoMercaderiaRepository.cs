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
                    "Fecha, NumeroComprobante, Observaciones, Estado, RevisionPedido " +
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
                    "Fecha, NumeroComprobante, Observaciones, Estado, RevisionPedido " +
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

            ingreso.RevisionPedido = Convert.ToInt32(registro["RevisionPedido"]);
            return ingreso;
        }

        public int GuardarPedido(Guid token, IngresoMercaderia ingreso, List<DetalleIngresoMercaderia> detalles)
        {
            using (var datos = new AccesoDatos())
            {
                datos.setearConsulta(@"
SET NOCOUNT ON;
SET XACT_ABORT ON;
BEGIN TRY
    BEGIN TRANSACTION;
    IF @Id = 0
    BEGIN
        SELECT @Id=IdIngreso FROM dbo.IngresosMercaderia WITH (UPDLOCK,HOLDLOCK)
        WHERE TokenPedido=@Token AND IdUsuario=@Usuario;
        IF @Id > 0
        BEGIN
            COMMIT;
            SELECT @Id;
            RETURN;
        END;
    END
    ELSE IF NOT EXISTS (SELECT 1 FROM dbo.IngresosMercaderia WITH (UPDLOCK,HOLDLOCK)
                        WHERE IdIngreso=@Id AND Estado=N'Pendiente' AND RevisionPedido=@Revision)
        THROW 50017, N'El pedido cambió o ya fue recibido. Volvé a abrirlo desde Pedidos de stock.', 1;

    IF NOT EXISTS (SELECT 1 FROM dbo.Proveedores WITH (HOLDLOCK) WHERE IdProveedor=@Proveedor AND Activo=1)
        THROW 50005, N'El proveedor ya no está disponible.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.Usuarios WITH (HOLDLOCK) WHERE IdUsuario=@Usuario AND Activo=1)
        THROW 50006, N'El responsable ya no está disponible.', 1;
    DECLARE @Filas TABLE (IdProducto int PRIMARY KEY, Cantidad decimal(18,3), Costo decimal(18,2));
    DECLARE @Xml xml=CONVERT(xml,@Detalles);
    INSERT @Filas SELECT d.value('@producto','int'),d.value('@cantidad','decimal(18,3)'),d.value('@costo','decimal(18,2)')
    FROM @Xml.nodes('/detalles/d') AS x(d);
    IF NOT EXISTS (SELECT 1 FROM @Filas) OR EXISTS (SELECT 1 FROM @Filas WHERE Cantidad<=0 OR Costo<0)
        THROW 50004, N'Revisá las cantidades y los costos del pedido.', 1;
    IF EXISTS (SELECT 1 FROM @Filas f LEFT JOIN dbo.Productos p WITH (HOLDLOCK) ON p.IdProducto=f.IdProducto
               WHERE p.IdProducto IS NULL OR p.Activo=0)
        THROW 50007, N'Un producto no existe o está inactivo.', 1;

    IF @Id=0
    BEGIN
        INSERT dbo.IngresosMercaderia (IdProveedor,IdUsuario,Observaciones,Estado,TokenPedido)
        VALUES(@Proveedor,@Usuario,@Observaciones,N'Pendiente',@Token);
        SET @Id=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE
    BEGIN
        UPDATE dbo.IngresosMercaderia SET IdProveedor=@Proveedor, Observaciones=@Observaciones,
            RevisionPedido=RevisionPedido+1 WHERE IdIngreso=@Id;
        DELETE dbo.DetalleIngresoMercaderia WHERE IdIngreso=@Id;
    END;
    INSERT dbo.DetalleIngresoMercaderia(IdIngreso,IdProducto,Cantidad,CostoUnitario)
    SELECT @Id,IdProducto,Cantidad,Costo FROM @Filas;
    COMMIT;
    SELECT @Id;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT>0 ROLLBACK;
    THROW;
END CATCH;");
                datos.setearParametro("@Id", ingreso.IdIngreso);
                datos.setearParametro("@Token", token);
                datos.setearParametro("@Revision", ingreso.RevisionPedido);
                datos.setearParametro("@Proveedor", ingreso.IdProveedor);
                datos.setearParametro("@Usuario", ingreso.IdUsuario);
                datos.setearParametro("@Observaciones", ingreso.Observaciones);
                datos.setearParametro("@Detalles", DetallesXml(detalles));
                return Convert.ToInt32(datos.ejecutarEscalar());
            }
        }

        public int RegistrarConfirmado(IngresoMercaderia ingreso, List<DetalleIngresoMercaderia> detalles)
        {
            return EjecutarConfirmacion(0, ingreso, DetallesXml(detalles));
        }

        private static string DetallesXml(IEnumerable<DetalleIngresoMercaderia> detalles)
        {
            return new System.Xml.Linq.XElement("detalles", detalles.Select(d =>
                new System.Xml.Linq.XElement("d", new System.Xml.Linq.XAttribute("producto", d.IdProducto),
                    new System.Xml.Linq.XAttribute("cantidad", d.Cantidad),
                    new System.Xml.Linq.XAttribute("costo", d.CostoUnitario)))).ToString();
        }

        public void CancelarPedido(int idIngreso, int revision)
        {
            using (var datos = new AccesoDatos())
            {
                datos.setearConsulta(@"
UPDATE dbo.IngresosMercaderia
SET Estado=N'Anulado', RevisionPedido=RevisionPedido+1
WHERE IdIngreso=@Id AND RevisionPedido=@Revision AND Estado=N'Pendiente' AND IdMovimiento IS NULL;
IF @@ROWCOUNT<>1 THROW 50017, N'El pedido cambió o ya no está en camino. Volvé a consultar su estado.', 1;");
                datos.setearParametro("@Id", idIngreso);
                datos.setearParametro("@Revision", revision);
                datos.ejecutarAccion();
            }
        }

        public void Confirmar(int idIngreso, int? revision = null)
        {
            EjecutarConfirmacion(idIngreso, null, "<detalles />", revision);
        }

        private int EjecutarConfirmacion(int idIngreso, IngresoMercaderia ingreso, string detallesXml, int? revision = null)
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
        IF NOT EXISTS (SELECT 1 FROM IngresosMercaderia WITH (UPDLOCK, HOLDLOCK) WHERE IdIngreso = @Id AND Estado = N'Pendiente' AND (@Revision IS NULL OR RevisionPedido=@Revision))
            THROW 50002, N'El ingreso cambió o ya fue recibido. Revisalo en Pedidos de stock.', 1;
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
                datos.setearParametro("@Revision", revision);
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
