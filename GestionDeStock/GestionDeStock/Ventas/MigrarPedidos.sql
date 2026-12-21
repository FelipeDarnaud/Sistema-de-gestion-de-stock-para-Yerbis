SET XACT_ABORT ON;
IF OBJECT_ID(N'dbo.PedidosVenta', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PedidosVenta (
        IdVenta int NOT NULL PRIMARY KEY REFERENCES dbo.Ventas(IdVenta),
        Token uniqueidentifier NOT NULL UNIQUE,
        Etapa tinyint NOT NULL DEFAULT 0 CHECK (Etapa BETWEEN 0 AND 2),
        IdFormaPago int NOT NULL REFERENCES dbo.FormasPago(IdFormaPago),
        Pagado bit NOT NULL,
        Envio bit NOT NULL,
        Localidad nvarchar(80) NULL,
        Direccion nvarchar(200) NULL,
        Telefono nvarchar(40) NOT NULL,
        Horario nvarchar(120) NULL,
        Observaciones nvarchar(500) NULL,
        CONSTRAINT CK_PedidosVenta_Entrega CHECK (
            (Envio=1 AND Localidad IS NOT NULL AND Direccion IS NOT NULL AND Horario IS NOT NULL)
            OR (Envio=0 AND Localidad IS NULL AND Direccion IS NULL AND Horario IS NULL))
    );
    CREATE INDEX IX_PedidosVenta_Etapa ON dbo.PedidosVenta(Etapa, IdVenta);
END;
GO
IF COL_LENGTH(N'dbo.PedidosVenta', N'Revision') IS NULL
    ALTER TABLE dbo.PedidosVenta ADD Revision int NOT NULL CONSTRAINT DF_PedidosVenta_Revision DEFAULT 0;
IF COL_LENGTH(N'dbo.PedidosVenta', N'PorcentajeDescuento') IS NULL
    ALTER TABLE dbo.PedidosVenta ADD PorcentajeDescuento decimal(5,2) NULL;
IF COL_LENGTH(N'dbo.PedidosVenta', N'IdMovimientoDevolucion') IS NULL
    ALTER TABLE dbo.PedidosVenta ADD IdMovimientoDevolucion int NULL REFERENCES dbo.MovimientosStock(IdMovimiento);
GO
-- Un faltante autorizado se refleja en el saldo y en los movimientos.
ALTER TABLE dbo.Productos DROP CONSTRAINT IF EXISTS CK_Productos_Stock;
ALTER TABLE dbo.DetalleMovimientoStock DROP CONSTRAINT IF EXISTS CK_DetalleMovimientoStock_StockAnterior;
ALTER TABLE dbo.DetalleMovimientoStock DROP CONSTRAINT IF EXISTS CK_DetalleMovimientoStock_StockPosterior;
GO
CREATE OR ALTER PROCEDURE dbo.Yerbis_GuardarPedido
    @Token uniqueidentifier, @Cliente int, @Usuario int, @FormaPago int,
    @Fecha date, @Descuento decimal(5,2), @Pagado bit, @Envio bit,
    @Localidad nvarchar(80), @Direccion nvarchar(200), @Telefono nvarchar(40),
    @Horario nvarchar(120), @Observaciones nvarchar(500), @Detalles xml, @EditarId int = NULL, @Revision int = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        DECLARE @Id int;
        SELECT @Id=p.IdVenta FROM dbo.PedidosVenta p WITH (UPDLOCK,HOLDLOCK)
        JOIN dbo.Ventas v ON v.IdVenta=p.IdVenta WHERE @EditarId IS NULL AND p.Token=@Token AND v.IdUsuario=@Usuario;
        IF @Id IS NOT NULL
        BEGIN
            COMMIT;
            SELECT @Id;
            RETURN;
        END;
        DECLARE @Cobrado decimal(18,2)=0;
        IF @EditarId IS NOT NULL
        BEGIN
            SELECT @Id=p.IdVenta
            FROM dbo.PedidosVenta p WITH (UPDLOCK,HOLDLOCK)
            WHERE p.IdVenta=@EditarId AND p.Etapa=0 AND p.Revision=@Revision;
            IF @Id IS NULL THROW 50113, N'El pedido cambió desde que lo abriste. Volvé a abrirlo desde Pedidos.', 1;
            IF NOT EXISTS (SELECT 1 FROM dbo.Ventas WHERE IdVenta=@Id AND Estado=N'Pendiente')
                THROW 50113, N'El pedido ya no está en preparación.', 1;
            SELECT @Cobrado=COALESCE(SUM(Importe),0) FROM dbo.DetallePagosVenta WHERE IdVenta=@Id;
        END;
        IF NOT EXISTS (SELECT 1 FROM dbo.Clientes WITH (HOLDLOCK) WHERE IdCliente=@Cliente AND Activo=1)
            THROW 50102, N'El cliente ya no está disponible.', 1;
        IF NOT EXISTS (SELECT 1 FROM dbo.Usuarios WITH (HOLDLOCK) WHERE IdUsuario=@Usuario AND Activo=1)
            THROW 50103, N'El responsable ya no está disponible.', 1;
        IF NOT EXISTS (SELECT 1 FROM dbo.FormasPago WITH (HOLDLOCK) WHERE IdFormaPago=@FormaPago AND Activo=1 AND Nombre IN (N'Efectivo',N'Transferencia'))
            THROW 50104, N'Elegí efectivo o transferencia.', 1;
        IF @Descuento < 0 OR @Descuento > 100 OR @Fecha IS NULL
            THROW 50101, N'Revisá la fecha y el descuento.', 1;
        DECLARE @Filas TABLE (IdProducto int PRIMARY KEY, Cantidad decimal(18,3), Precio decimal(18,2), Costo decimal(18,2), Subtotal decimal(18,2));
        INSERT @Filas(IdProducto,Cantidad,Precio)
        SELECT d.value('@id','int'), d.value('@cantidad','decimal(18,3)'), d.value('@precio','decimal(18,2)')
        FROM @Detalles.nodes('/items/item') AS x(d);
        IF NOT EXISTS (SELECT 1 FROM @Filas) OR EXISTS (SELECT 1 FROM @Filas WHERE Cantidad<=0)
            THROW 50106, N'Agregá productos con cantidades positivas.', 1;
        UPDATE f SET Costo=COALESCE(d.CostoUnitario,p.CostoActual), Subtotal=ROUND(f.Cantidad*f.Precio,2)
        FROM @Filas f JOIN dbo.Productos p WITH (HOLDLOCK) ON p.IdProducto=f.IdProducto
        LEFT JOIN dbo.DetalleVentas d ON d.IdVenta=@EditarId AND d.IdProducto=f.IdProducto AND d.PrecioUnitario=f.Precio
        WHERE (p.Activo=1 AND p.PrecioVentaActual=f.Precio) OR d.IdDetalleVenta IS NOT NULL;
        IF EXISTS (SELECT 1 FROM @Filas WHERE Costo IS NULL)
            THROW 50109, N'Un producto cambió de precio o dejó de estar activo. Revisá el carrito.', 1;
        DECLARE @Subtotal decimal(18,2)=(SELECT SUM(Subtotal) FROM @Filas);
        DECLARE @ImporteDescuento decimal(18,2)=ROUND(@Subtotal*@Descuento/100,2);
        DECLARE @Total decimal(18,2)=@Subtotal-@ImporteDescuento;
        DECLARE @FechaVenta datetime2(0)=DATEADD(second,
            DATEDIFF(second,CONVERT(date,SYSDATETIME()),SYSDATETIME()),CONVERT(datetime2(0),@Fecha));
        IF @EditarId IS NULL
        BEGIN
            INSERT dbo.Ventas(IdCliente,IdUsuario,Fecha,Subtotal,Descuento,Total,Estado)
            VALUES(@Cliente,@Usuario,@FechaVenta,@Subtotal,@ImporteDescuento,@Total,N'Pendiente');
            SET @Id=CONVERT(int,SCOPE_IDENTITY());
            INSERT dbo.PedidosVenta(IdVenta,Token,IdFormaPago,Pagado,Envio,Localidad,Direccion,Telefono,Horario,Observaciones,PorcentajeDescuento)
            VALUES(@Id,@Token,@FormaPago,IIF(@Total=0,1,@Pagado),@Envio,@Localidad,@Direccion,@Telefono,@Horario,@Observaciones,@Descuento);
        END
        ELSE
        BEGIN
            UPDATE dbo.Ventas SET IdCliente=@Cliente,
                Fecha=CASE WHEN CONVERT(date,Fecha)=@Fecha THEN Fecha ELSE @FechaVenta END,
                Subtotal=@Subtotal, Descuento=@ImporteDescuento, Total=@Total WHERE IdVenta=@Id;
            UPDATE dbo.PedidosVenta SET IdFormaPago=@FormaPago, Pagado=IIF(@Pagado=1 OR @Cobrado>=@Total,1,0),
                Envio=@Envio, Localidad=@Localidad, Direccion=@Direccion, Telefono=@Telefono, Horario=@Horario,
                Observaciones=@Observaciones, PorcentajeDescuento=@Descuento, Revision=Revision+1 WHERE IdVenta=@Id;
            DELETE dbo.DetalleVentas WHERE IdVenta=@Id;
        END;
        INSERT dbo.DetalleVentas(IdVenta,IdProducto,Cantidad,PrecioUnitario,CostoUnitario,Subtotal)
        SELECT @Id,IdProducto,Cantidad,Precio,Costo,Subtotal FROM @Filas;
        IF @Pagado=1 AND @Total>@Cobrado
            INSERT dbo.DetallePagosVenta(IdVenta,IdFormaPago,Importe) VALUES(@Id,@FormaPago,@Total-@Cobrado);
        COMMIT;
        SELECT @Id;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT>0 ROLLBACK;
        THROW;
    END CATCH
END;
GO
CREATE OR ALTER PROCEDURE dbo.Yerbis_ActualizarPedido
    @Id int, @Usuario int, @Accion varchar(16), @RevisionEsperada int = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        DECLARE @Etapa tinyint, @Pagado bit, @FormaPago int, @Obs nvarchar(500), @Saldo decimal(18,2), @RevisionActual int;
        SELECT @Etapa=p.Etapa,@Pagado=p.Pagado,@FormaPago=p.IdFormaPago,@Obs=p.Observaciones,@RevisionActual=p.Revision
        FROM dbo.PedidosVenta p WITH (UPDLOCK,HOLDLOCK) WHERE p.IdVenta=@Id;
        IF @Etapa IS NULL
            THROW 50111, N'El pedido no existe.', 1;
        IF NOT EXISTS (SELECT 1 FROM dbo.Usuarios WITH (HOLDLOCK) WHERE IdUsuario=@Usuario AND Activo=1)
            THROW 50103, N'El responsable ya no está disponible.', 1;
        IF @Accion='armar_forzar' AND (@RevisionEsperada IS NULL OR @RevisionActual<>@RevisionEsperada)
            THROW 50113, N'El pedido cambió. Revisalo antes de confirmar el faltante.', 1;
        IF @Accion IN ('armar','armar_forzar') AND @Etapa=0
        BEGIN
            DECLARE @Tipo int=(SELECT IdTipoMovimiento FROM dbo.TiposMovimiento WHERE Nombre=N'Salida por venta');
            IF @Tipo IS NULL THROW 50105, N'Falta el tipo de movimiento Salida por venta.', 1;
            DECLARE @Items TABLE(IdProducto int PRIMARY KEY,Cantidad decimal(18,3),Anterior decimal(18,3),Activo bit);
            INSERT @Items(IdProducto,Cantidad,Anterior,Activo)
            SELECT d.IdProducto,d.Cantidad,p.StockActual,p.Activo FROM dbo.DetalleVentas d
            JOIN dbo.Productos p WITH (UPDLOCK,HOLDLOCK) ON p.IdProducto=d.IdProducto WHERE d.IdVenta=@Id;
            IF NOT EXISTS (SELECT 1 FROM @Items) OR EXISTS (SELECT 1 FROM @Items WHERE Activo=0)
                THROW 50108, N'El pedido no tiene artículos disponibles o contiene un producto inactivo.', 1;
            IF EXISTS (SELECT 1 FROM @Items WHERE Anterior<Cantidad)
            BEGIN
                IF @Accion='armar'
                BEGIN
                    DECLARE @Faltantes nvarchar(2048);
                    SELECT @Faltantes=LEFT(STRING_AGG(CONVERT(nvarchar(max),CONCAT(p.Codigo, N' (pedido ',
                        i.Cantidad, N', stock ', i.Anterior, N')')), N', '),1800)
                    FROM @Items i JOIN dbo.Productos p ON p.IdProducto=i.IdProducto WHERE i.Anterior<i.Cantidad;
                    THROW 50116, @Faltantes, 1;
                END;
                SET @Obs=LEFT(CONCAT(N'Armado con faltante autorizado. ',@Obs),500);
            END;
            INSERT dbo.MovimientosStock(IdTipoMovimiento,IdUsuario,Motivo,Observaciones,Estado)
            VALUES(@Tipo,@Usuario,N'Venta #'+CONVERT(nvarchar(20),@Id),@Obs,N'Confirmado');
            DECLARE @Movimiento int=CONVERT(int,SCOPE_IDENTITY());
            INSERT dbo.DetalleMovimientoStock(IdMovimiento,IdProducto,Cantidad,StockAnterior,StockPosterior)
            SELECT @Movimiento,IdProducto,Cantidad,Anterior,Anterior-Cantidad FROM @Items;
            UPDATE p SET StockActual=i.Anterior-i.Cantidad
            FROM dbo.Productos p JOIN @Items i ON p.IdProducto=i.IdProducto;
            UPDATE dbo.Ventas SET Estado=N'Confirmada',IdMovimiento=@Movimiento WHERE IdVenta=@Id AND Estado=N'Pendiente';
            IF @@ROWCOUNT<>1 THROW 50112, N'La venta ya cambió de estado.', 1;
            UPDATE dbo.PedidosVenta SET Etapa=1 WHERE IdVenta=@Id;
        END
        ELSE IF @Accion='cancelar' AND @Etapa=1
        BEGIN
            DECLARE @Salida int, @Entrada int, @TipoEntrada int;
            SELECT @Salida=IdMovimiento FROM dbo.Ventas WITH (UPDLOCK,HOLDLOCK)
            WHERE IdVenta=@Id AND Estado=N'Confirmada';
            SELECT @TipoEntrada=IdTipoMovimiento FROM dbo.TiposMovimiento WHERE Nombre=N'Entrada';
            IF @Salida IS NULL OR @TipoEntrada IS NULL
                THROW 50115, N'No se encontró la salida original o falta el tipo de movimiento Entrada.', 1;
            DECLARE @Devolucion TABLE(IdProducto int PRIMARY KEY,Cantidad decimal(18,3),Anterior decimal(18,3));
            INSERT @Devolucion
            SELECT d.IdProducto,d.Cantidad,p.StockActual FROM dbo.DetalleMovimientoStock d
            JOIN dbo.Productos p WITH (UPDLOCK,HOLDLOCK) ON p.IdProducto=d.IdProducto
            WHERE d.IdMovimiento=@Salida;
            IF NOT EXISTS (SELECT 1 FROM @Devolucion)
                THROW 50115, N'El movimiento original no tiene artículos para devolver.', 1;
            INSERT dbo.MovimientosStock(IdTipoMovimiento,IdUsuario,Motivo,Observaciones,Estado)
            VALUES(@TipoEntrada,@Usuario,N'Cancelación del pedido #'+CONVERT(nvarchar(20),@Id),
                N'Devolución de stock por cancelación de un pedido armado.',N'Confirmado');
            SET @Entrada=CONVERT(int,SCOPE_IDENTITY());
            INSERT dbo.DetalleMovimientoStock(IdMovimiento,IdProducto,Cantidad,StockAnterior,StockPosterior)
            SELECT @Entrada,IdProducto,Cantidad,Anterior,Anterior+Cantidad FROM @Devolucion;
            UPDATE p SET StockActual=d.Anterior+d.Cantidad FROM dbo.Productos p JOIN @Devolucion d ON d.IdProducto=p.IdProducto;
            UPDATE dbo.Ventas SET Estado=N'Anulada' WHERE IdVenta=@Id;
            UPDATE dbo.PedidosVenta SET Etapa=2, IdMovimientoDevolucion=@Entrada WHERE IdVenta=@Id;
        END
        ELSE IF (@Accion='pagar' AND @Etapa<2 AND @Pagado=0)
            OR (@Accion IN ('entregar','entregar_pago') AND @Etapa=1)
        BEGIN
            IF @Accion='entregar' AND @Pagado=0
                THROW 50117, N'Para finalizar este pedido confirmá el cobro pendiente.', 1;
            IF @Accion IN ('pagar','entregar_pago') AND @Pagado=0
            BEGIN
                SELECT @Saldo=v.Total-COALESCE(SUM(d.Importe),0)
                FROM dbo.Ventas v LEFT JOIN dbo.DetallePagosVenta d ON d.IdVenta=v.IdVenta
                WHERE v.IdVenta=@Id GROUP BY v.Total;
                IF @Saldo>0
                    INSERT dbo.DetallePagosVenta(IdVenta,IdFormaPago,Importe) VALUES(@Id,@FormaPago,@Saldo);
            END;
            UPDATE dbo.PedidosVenta SET Pagado=1, Revision=Revision+1,
                Etapa=CASE WHEN @Accion IN ('entregar','entregar_pago') THEN 2 ELSE Etapa END WHERE IdVenta=@Id;
        END
        ELSE THROW 50112, N'El pedido ya cambió o la acción no corresponde a su estado.', 1;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT>0 ROLLBACK;
        THROW;
    END CATCH
END;
GO
