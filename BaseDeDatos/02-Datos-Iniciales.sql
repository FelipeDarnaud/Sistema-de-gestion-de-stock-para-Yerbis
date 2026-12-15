USE YerbisStock;
GO

SET XACT_ABORT ON;
BEGIN TRANSACTION;

INSERT dbo.Roles (Nombre, Descripcion) VALUES
    (N'Admin', N'Administración del sistema'),
    (N'GestorStock', N'Operaciones de stock'),
    (N'GestorVentas', N'Operaciones de ventas'),
    (N'GestorGeneral', N'Operaciones de stock y ventas');

INSERT dbo.Usuarios (IdRol, Nombre, Apellido, NombreUsuario, PasswordHash)
SELECT IdRol, N'Administrador', N'Yerbis', N'admin', N'!LOGIN_PENDIENTE_SIN_CREDENCIALES!'
FROM dbo.Roles WHERE Nombre = N'Admin';

INSERT dbo.Categorias (Nombre) VALUES (N'General');
INSERT dbo.TiposMovimiento (Nombre) VALUES (N'Entrada'), (N'Salida por venta'), (N'Salida sin cargo');
INSERT dbo.FormasPago (Nombre) VALUES (N'Transferencia'), (N'Efectivo'), (N'Mercado Pago'), (N'Tarjeta Débito');

COMMIT;
