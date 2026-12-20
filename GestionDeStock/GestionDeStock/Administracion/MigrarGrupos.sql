SET XACT_ABORT ON;
BEGIN TRANSACTION;
IF OBJECT_ID(N'dbo.UsuarioRol', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.UsuarioRol (
        IdUsuario int NOT NULL REFERENCES dbo.Usuarios(IdUsuario),
        IdRol int NOT NULL REFERENCES dbo.Roles(IdRol),
        CONSTRAINT PK_UsuarioRol PRIMARY KEY (IdUsuario, IdRol)
    );
    CREATE INDEX IX_UsuarioRol_IdRol ON dbo.UsuarioRol(IdRol, IdUsuario);
    INSERT dbo.UsuarioRol (IdUsuario, IdRol) SELECT IdUsuario, IdRol FROM dbo.Usuarios;
    DECLARE @Mapa TABLE (Rol nvarchar(80), Permiso nvarchar(100), Descripcion nvarchar(250));
    INSERT @Mapa VALUES
        (N'GestorStock',N'STOCK',N'Acceder a Stock'),
        (N'GestorVentas',N'VENTAS',N'Acceder a Ventas'),
        (N'GestorGeneral',N'STOCK',N'Acceder a Stock'),
        (N'GestorGeneral',N'VENTAS',N'Acceder a Ventas'),
        (N'Admin',N'ACTIVAR_DESACTIVAR_STOCK',N'Activar y desactivar productos y proveedores');
    INSERT dbo.Permisos (Nombre, Descripcion)
        SELECT DISTINCT m.Permiso, m.Descripcion FROM @Mapa m
        WHERE NOT EXISTS (SELECT 1 FROM dbo.Permisos p WHERE p.Nombre=m.Permiso);
    INSERT dbo.RolPermiso (IdRol, IdPermiso)
        SELECT r.IdRol,p.IdPermiso FROM @Mapa m
        JOIN dbo.Roles r ON r.Nombre=m.Rol JOIN dbo.Permisos p ON p.Nombre=m.Permiso
        WHERE NOT EXISTS (SELECT 1 FROM dbo.RolPermiso rp WHERE rp.IdRol=r.IdRol AND rp.IdPermiso=p.IdPermiso);
END;
IF NOT EXISTS (SELECT 1 FROM dbo.Permisos WITH (UPDLOCK, HOLDLOCK) WHERE Nombre = N'EDITAR_CATALOGO_STOCK')
BEGIN
    INSERT dbo.Permisos (Nombre, Descripcion)
        VALUES (N'EDITAR_CATALOGO_STOCK', N'Editar productos y proveedores de Stock');

    DECLARE @EditarCatalogoStock int = CONVERT(int, SCOPE_IDENTITY());
    INSERT dbo.RolPermiso (IdRol, IdPermiso)
        SELECT IdRol, @EditarCatalogoStock FROM dbo.Roles WHERE Nombre = N'GestorGeneral';
END;
-- Las altas antes estaban habilitadas para todos los grupos con acceso a Stock.
-- El permiso se asigna una sola vez para respetar las bajas posteriores.
IF NOT EXISTS (SELECT 1 FROM dbo.Permisos WITH (UPDLOCK, HOLDLOCK) WHERE Nombre = N'AGREGAR_CATALOGO_STOCK')
BEGIN
    INSERT dbo.Permisos (Nombre, Descripcion)
        VALUES (N'AGREGAR_CATALOGO_STOCK', N'Agregar productos y proveedores de Stock');

    DECLARE @AgregarCatalogoStock int = CONVERT(int, SCOPE_IDENTITY());
    INSERT dbo.RolPermiso (IdRol, IdPermiso)
        SELECT rp.IdRol, @AgregarCatalogoStock
        FROM dbo.RolPermiso rp
        JOIN dbo.Permisos p ON p.IdPermiso = rp.IdPermiso
        WHERE p.Nombre = N'STOCK';
END;
-- Cada permiso nuevo hereda una sola vez los accesos anteriores del modulo.
DECLARE @AccionesModulo TABLE (Nombre nvarchar(100), Descripcion nvarchar(250), PermisoAnterior nvarchar(100));
INSERT @AccionesModulo VALUES
    (N'REGISTRAR_INGRESOS_STOCK', N'Registrar y confirmar ingresos de mercadería', N'STOCK'),
    (N'AJUSTAR_INVENTARIO_STOCK', N'Registrar ajustes de inventario', N'STOCK'),
    (N'REGISTRAR_VENTAS', N'Registrar ventas', N'VENTAS'),
    (N'AGREGAR_CLIENTES_VENTAS', N'Agregar clientes al registrar una venta', N'VENTAS'),
    (N'EXPORTAR_HISTORIAL_VENTAS', N'Exportar historial de ventas a CSV', N'VENTAS');

DECLARE @AccionesNuevas TABLE (IdPermiso int, Nombre nvarchar(100));
INSERT dbo.Permisos (Nombre, Descripcion)
    OUTPUT inserted.IdPermiso, inserted.Nombre INTO @AccionesNuevas
    SELECT a.Nombre, a.Descripcion
    FROM @AccionesModulo a
    WHERE NOT EXISTS (SELECT 1 FROM dbo.Permisos p WITH (UPDLOCK, HOLDLOCK) WHERE p.Nombre = a.Nombre);

INSERT dbo.RolPermiso (IdRol, IdPermiso)
    SELECT rp.IdRol, n.IdPermiso
    FROM @AccionesNuevas n
    JOIN @AccionesModulo a ON a.Nombre = n.Nombre
    JOIN dbo.Permisos p ON p.Nombre = a.PermisoAnterior
    JOIN dbo.RolPermiso rp ON rp.IdPermiso = p.IdPermiso;

UPDATE dbo.Permisos
SET Descripcion = N'Registrar compras de mercadería'
WHERE Nombre = N'REGISTRAR_INGRESOS_STOCK' AND Descripcion = N'Registrar y confirmar ingresos de mercadería';

DELETE FROM @AccionesNuevas;
DELETE FROM @AccionesModulo;
INSERT @AccionesModulo VALUES
    (N'AGREGAR_PRODUCTOS_STOCK', N'Agregar productos', N'AGREGAR_CATALOGO_STOCK'),
    (N'AGREGAR_PROVEEDORES_STOCK', N'Agregar proveedores', N'AGREGAR_CATALOGO_STOCK'),
    (N'EDITAR_PRODUCTOS_STOCK', N'Editar productos', N'EDITAR_CATALOGO_STOCK'),
    (N'EDITAR_PROVEEDORES_STOCK', N'Editar proveedores', N'EDITAR_CATALOGO_STOCK'),
    (N'ACTIVAR_PRODUCTOS_STOCK', N'Activar productos', N'ACTIVAR_DESACTIVAR_STOCK'),
    (N'ACTIVAR_PROVEEDORES_STOCK', N'Activar proveedores', N'ACTIVAR_DESACTIVAR_STOCK'),
    (N'DESACTIVAR_PRODUCTOS_STOCK', N'Desactivar productos', N'ACTIVAR_DESACTIVAR_STOCK'),
    (N'DESACTIVAR_PROVEEDORES_STOCK', N'Desactivar proveedores', N'ACTIVAR_DESACTIVAR_STOCK'),
    (N'SUMAR_INVENTARIO_STOCK', N'Sumar unidades por ajuste de inventario', N'AJUSTAR_INVENTARIO_STOCK'),
    (N'DESCONTAR_INVENTARIO_STOCK', N'Descontar unidades por ajuste de inventario', N'AJUSTAR_INVENTARIO_STOCK'),
    (N'CONFIRMAR_INGRESOS_PENDIENTES_STOCK', N'Confirmar ingresos pendientes', N'REGISTRAR_INGRESOS_STOCK');

INSERT dbo.Permisos (Nombre, Descripcion)
    OUTPUT inserted.IdPermiso, inserted.Nombre INTO @AccionesNuevas
    SELECT a.Nombre, a.Descripcion
    FROM @AccionesModulo a
    WHERE NOT EXISTS (SELECT 1 FROM dbo.Permisos p WITH (UPDLOCK, HOLDLOCK) WHERE p.Nombre = a.Nombre);

INSERT dbo.RolPermiso (IdRol, IdPermiso)
    SELECT rp.IdRol, n.IdPermiso
    FROM @AccionesNuevas n
    JOIN @AccionesModulo a ON a.Nombre = n.Nombre
    JOIN dbo.Permisos p ON p.Nombre = a.PermisoAnterior
    JOIN dbo.RolPermiso rp ON rp.IdPermiso = p.IdPermiso;

COMMIT;
