-- Los permisos nuevos heredan una sola vez el alcance que ya tenía cada grupo.
-- Volver a ejecutar esta migración conserva las revocaciones hechas desde el editor.
SET XACT_ABORT ON;
BEGIN TRANSACTION;

DECLARE @Catalogo TABLE (Codigo nvarchar(100), Descripcion nvarchar(250), Anterior nvarchar(100));
INSERT @Catalogo VALUES
    (N'VER_DASHBOARD_STOCK', N'Ver el panel de stock', N'STOCK'),
    (N'VER_PRODUCTOS_STOCK', N'Consultar productos', N'STOCK'),
    (N'VER_MOVIMIENTOS_STOCK', N'Consultar movimientos y estados', N'STOCK'),
    (N'VER_DETALLE_MOVIMIENTOS_STOCK', N'Consultar el detalle de un movimiento', N'STOCK'),
    (N'VER_INGRESOS_STOCK', N'Abrir el formulario de ingreso y ajustes', N'STOCK'),
    (N'VER_PEDIDOS_STOCK', N'Consultar las listas de pedidos', N'STOCK'),
    (N'VER_DETALLE_PEDIDOS_STOCK', N'Consultar el detalle de un pedido', N'STOCK'),
    (N'EDITAR_PEDIDOS_STOCK', N'Editar pedidos en camino', N'REGISTRAR_INGRESOS_STOCK'),
    (N'CANCELAR_PEDIDOS_STOCK', N'Cancelar pedidos en camino', N'REGISTRAR_INGRESOS_STOCK'),
    (N'VER_PROVEEDORES_STOCK', N'Consultar proveedores', N'STOCK'),
    (N'VER_DASHBOARD_VENTAS', N'Ver el panel de ventas', N'VENTAS'),
    (N'VER_PEDIDOS_VENTAS', N'Consultar las listas de pedidos', N'VENTAS'),
    (N'VER_DETALLE_PEDIDOS_VENTAS', N'Consultar productos y datos de entrega', N'VENTAS'),
    (N'EDITAR_PEDIDOS_VENTAS', N'Editar pedidos en preparación', N'REGISTRAR_VENTAS'),
    (N'COBRAR_PEDIDOS_VENTAS', N'Registrar el cobro de un pedido', N'REGISTRAR_VENTAS'),
    (N'ARMAR_PEDIDOS_VENTAS', N'Armar pedidos y descontar stock', N'REGISTRAR_VENTAS'),
    (N'ARMAR_FALTANTE_VENTAS', N'Autorizar armado con faltante', N'REGISTRAR_VENTAS'),
    (N'ENTREGAR_PEDIDOS_VENTAS', N'Confirmar envíos o retiros', N'REGISTRAR_VENTAS'),
    (N'CANCELAR_PEDIDOS_VENTAS', N'Cancelar pedidos armados y devolver stock', N'REGISTRAR_VENTAS'),
    (N'VER_HISTORIAL_VENTAS', N'Consultar el historial de ventas', N'VENTAS'),
    (N'VER_DETALLE_HISTORIAL_VENTAS', N'Consultar el detalle de una venta', N'VENTAS');

DECLARE @Nuevos TABLE (IdPermiso int, Codigo nvarchar(100));
INSERT dbo.Permisos (Nombre, Descripcion)
OUTPUT inserted.IdPermiso, inserted.Nombre INTO @Nuevos
SELECT c.Codigo,c.Descripcion
FROM @Catalogo c
WHERE NOT EXISTS (SELECT 1 FROM dbo.Permisos WITH (UPDLOCK,HOLDLOCK) WHERE Nombre=c.Codigo);

INSERT dbo.RolPermiso (IdRol, IdPermiso)
SELECT rp.IdRol,n.IdPermiso
FROM @Nuevos n JOIN @Catalogo c ON c.Codigo=n.Codigo
JOIN dbo.Permisos p ON p.Nombre=c.Anterior JOIN dbo.RolPermiso rp ON rp.IdPermiso=p.IdPermiso;

COMMIT;
