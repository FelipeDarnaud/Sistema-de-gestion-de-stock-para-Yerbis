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
COMMIT;
