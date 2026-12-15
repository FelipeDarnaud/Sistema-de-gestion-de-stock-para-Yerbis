/*
    YerbisStock - Base de datos para el sistema de gestión de stock y ventas
    SQL Server

    Este script crea la base de datos y sus 30 tablas.
    No inserta datos iniciales: los catálogos y usuarios se cargarán después.

    Ejecutar desde SQL Server Management Studio (SSMS).
*/

USE master;
GO

IF DB_ID(N'YerbisStock') IS NULL
BEGIN
    CREATE DATABASE YerbisStock;
END;
GO

USE YerbisStock;
GO

/* =========================================================
   1. SEGURIDAD Y USUARIOS
   ========================================================= */

CREATE TABLE dbo.Roles (
    IdRol           INT IDENTITY(1,1) NOT NULL,
    Nombre          NVARCHAR(80) NOT NULL,
    Descripcion     NVARCHAR(250) NULL,
    Activo          BIT NOT NULL CONSTRAINT DF_Roles_Activo DEFAULT (1),
    CONSTRAINT PK_Roles PRIMARY KEY (IdRol),
    CONSTRAINT UQ_Roles_Nombre UNIQUE (Nombre)
);
GO

CREATE TABLE dbo.Permisos (
    IdPermiso       INT IDENTITY(1,1) NOT NULL,
    Nombre          NVARCHAR(100) NOT NULL,
    Descripcion     NVARCHAR(250) NULL,
    CONSTRAINT PK_Permisos PRIMARY KEY (IdPermiso),
    CONSTRAINT UQ_Permisos_Nombre UNIQUE (Nombre)
);
GO

CREATE TABLE dbo.RolPermiso (
    IdRol           INT NOT NULL,
    IdPermiso       INT NOT NULL,
    CONSTRAINT PK_RolPermiso PRIMARY KEY (IdRol, IdPermiso),
    CONSTRAINT FK_RolPermiso_Roles FOREIGN KEY (IdRol)
        REFERENCES dbo.Roles (IdRol),
    CONSTRAINT FK_RolPermiso_Permisos FOREIGN KEY (IdPermiso)
        REFERENCES dbo.Permisos (IdPermiso)
);
GO

CREATE TABLE dbo.Usuarios (
    IdUsuario       INT IDENTITY(1,1) NOT NULL,
    IdRol           INT NOT NULL,
    Nombre          NVARCHAR(100) NOT NULL,
    Apellido        NVARCHAR(100) NOT NULL,
    Email           NVARCHAR(254) NULL,
    NombreUsuario   NVARCHAR(60) NOT NULL,
    PasswordHash    NVARCHAR(500) NOT NULL,
    Activo          BIT NOT NULL CONSTRAINT DF_Usuarios_Activo DEFAULT (1),
    FechaCreacion   DATETIME2(0) NOT NULL CONSTRAINT DF_Usuarios_FechaCreacion DEFAULT (SYSDATETIME()),
    CONSTRAINT PK_Usuarios PRIMARY KEY (IdUsuario),
    CONSTRAINT UQ_Usuarios_NombreUsuario UNIQUE (NombreUsuario),
    CONSTRAINT FK_Usuarios_Roles FOREIGN KEY (IdRol)
        REFERENCES dbo.Roles (IdRol)
);
GO

CREATE UNIQUE INDEX UX_Usuarios_Email
    ON dbo.Usuarios (Email)
    WHERE Email IS NOT NULL;
GO

/* =========================================================
   2. PRODUCTOS, CATEGORÍAS E HISTORIAL DE PRECIOS
   ========================================================= */

CREATE TABLE dbo.Categorias (
    IdCategoria     INT IDENTITY(1,1) NOT NULL,
    Nombre          NVARCHAR(100) NOT NULL,
    Descripcion     NVARCHAR(250) NULL,
    Activo          BIT NOT NULL CONSTRAINT DF_Categorias_Activo DEFAULT (1),
    CONSTRAINT PK_Categorias PRIMARY KEY (IdCategoria),
    CONSTRAINT UQ_Categorias_Nombre UNIQUE (Nombre)
);
GO

CREATE TABLE dbo.Productos (
    IdProducto          INT IDENTITY(1,1) NOT NULL,
    IdCategoria         INT NOT NULL,
    Codigo              NVARCHAR(50) NOT NULL,
    Nombre              NVARCHAR(150) NOT NULL,
    Descripcion         NVARCHAR(500) NULL,
    PrecioVentaActual   DECIMAL(18,2) NOT NULL,
    CostoActual         DECIMAL(18,2) NOT NULL,
    StockActual         DECIMAL(18,3) NOT NULL CONSTRAINT DF_Productos_Stock DEFAULT (0),
    StockMinimo         DECIMAL(18,3) NOT NULL CONSTRAINT DF_Productos_StockMinimo DEFAULT (0),
    Activo              BIT NOT NULL CONSTRAINT DF_Productos_Activo DEFAULT (1),
    FechaCreacion       DATETIME2(0) NOT NULL CONSTRAINT DF_Productos_FechaCreacion DEFAULT (SYSDATETIME()),
    CONSTRAINT PK_Productos PRIMARY KEY (IdProducto),
    CONSTRAINT UQ_Productos_Codigo UNIQUE (Codigo),
    CONSTRAINT FK_Productos_Categorias FOREIGN KEY (IdCategoria)
        REFERENCES dbo.Categorias (IdCategoria),
    CONSTRAINT CK_Productos_Precio CHECK (PrecioVentaActual >= 0),
    CONSTRAINT CK_Productos_Costo CHECK (CostoActual >= 0),
    CONSTRAINT CK_Productos_Stock CHECK (StockActual >= 0),
    CONSTRAINT CK_Productos_StockMinimo CHECK (StockMinimo >= 0)
);
GO

CREATE INDEX IX_Productos_Nombre ON dbo.Productos (Nombre);
CREATE INDEX IX_Productos_IdCategoria ON dbo.Productos (IdCategoria);
GO

CREATE TABLE dbo.HistorialPreciosProductos (
    IdHistorial      INT IDENTITY(1,1) NOT NULL,
    IdProducto       INT NOT NULL,
    IdUsuario        INT NOT NULL,
    CostoAnterior    DECIMAL(18,2) NULL,
    CostoNuevo       DECIMAL(18,2) NOT NULL,
    PrecioAnterior   DECIMAL(18,2) NULL,
    PrecioNuevo      DECIMAL(18,2) NOT NULL,
    FechaHora        DATETIME2(0) NOT NULL CONSTRAINT DF_HistorialPrecios_Fecha DEFAULT (SYSDATETIME()),
    Observaciones    NVARCHAR(500) NULL,
    CONSTRAINT PK_HistorialPreciosProductos PRIMARY KEY (IdHistorial),
    CONSTRAINT FK_HistorialPrecios_Productos FOREIGN KEY (IdProducto)
        REFERENCES dbo.Productos (IdProducto),
    CONSTRAINT FK_HistorialPrecios_Usuarios FOREIGN KEY (IdUsuario)
        REFERENCES dbo.Usuarios (IdUsuario),
    CONSTRAINT CK_HistorialPrecios_Costos CHECK (CostoNuevo >= 0 AND (CostoAnterior IS NULL OR CostoAnterior >= 0)),
    CONSTRAINT CK_HistorialPrecios_Precios CHECK (PrecioNuevo >= 0 AND (PrecioAnterior IS NULL OR PrecioAnterior >= 0))
);
GO

/* =========================================================
   3. PROVEEDORES Y RELACIÓN PROVEEDOR-PRODUCTO
   ========================================================= */

CREATE TABLE dbo.Proveedores (
    IdProveedor     INT IDENTITY(1,1) NOT NULL,
    Nombre          NVARCHAR(150) NOT NULL,
    CUIT            NVARCHAR(20) NULL,
    Telefono        NVARCHAR(40) NULL,
    Email           NVARCHAR(254) NULL,
    Direccion       NVARCHAR(250) NULL,
    Activo          BIT NOT NULL CONSTRAINT DF_Proveedores_Activo DEFAULT (1),
    CONSTRAINT PK_Proveedores PRIMARY KEY (IdProveedor)
);
GO

CREATE UNIQUE INDEX UX_Proveedores_CUIT
    ON dbo.Proveedores (CUIT)
    WHERE CUIT IS NOT NULL;
GO

CREATE TABLE dbo.ProveedorProducto (
    IdProveedor       INT NOT NULL,
    IdProducto        INT NOT NULL,
    CodigoProveedor   NVARCHAR(80) NULL,
    CostoReferencia   DECIMAL(18,2) NULL,
    CONSTRAINT PK_ProveedorProducto PRIMARY KEY (IdProveedor, IdProducto),
    CONSTRAINT FK_ProveedorProducto_Proveedores FOREIGN KEY (IdProveedor)
        REFERENCES dbo.Proveedores (IdProveedor),
    CONSTRAINT FK_ProveedorProducto_Productos FOREIGN KEY (IdProducto)
        REFERENCES dbo.Productos (IdProducto),
    CONSTRAINT CK_ProveedorProducto_Costo CHECK (CostoReferencia IS NULL OR CostoReferencia >= 0)
);
GO

/* =========================================================
   4. TIPOS Y MOVIMIENTOS DE STOCK
   ========================================================= */

CREATE TABLE dbo.TiposMovimiento (
    IdTipoMovimiento INT IDENTITY(1,1) NOT NULL,
    Nombre           NVARCHAR(60) NOT NULL,
    Descripcion      NVARCHAR(250) NULL,
    CONSTRAINT PK_TiposMovimiento PRIMARY KEY (IdTipoMovimiento),
    CONSTRAINT UQ_TiposMovimiento_Nombre UNIQUE (Nombre)
);
GO

CREATE TABLE dbo.MovimientosStock (
    IdMovimiento       INT IDENTITY(1,1) NOT NULL,
    IdTipoMovimiento   INT NOT NULL,
    IdUsuario          INT NOT NULL,
    Fecha              DATETIME2(0) NOT NULL CONSTRAINT DF_MovimientosStock_Fecha DEFAULT (SYSDATETIME()),
    Motivo             NVARCHAR(200) NOT NULL,
    Observaciones      NVARCHAR(500) NULL,
    Estado             NVARCHAR(30) NOT NULL CONSTRAINT DF_MovimientosStock_Estado DEFAULT (N'Confirmado'),
    CONSTRAINT PK_MovimientosStock PRIMARY KEY (IdMovimiento),
    CONSTRAINT FK_MovimientosStock_Tipos FOREIGN KEY (IdTipoMovimiento)
        REFERENCES dbo.TiposMovimiento (IdTipoMovimiento),
    CONSTRAINT FK_MovimientosStock_Usuarios FOREIGN KEY (IdUsuario)
        REFERENCES dbo.Usuarios (IdUsuario),
    CONSTRAINT CK_MovimientosStock_Estado CHECK (Estado IN (N'Pendiente', N'Confirmado', N'Anulado'))
);
GO

CREATE INDEX IX_MovimientosStock_Fecha ON dbo.MovimientosStock (Fecha);
CREATE INDEX IX_MovimientosStock_Tipo ON dbo.MovimientosStock (IdTipoMovimiento);
GO

CREATE TABLE dbo.DetalleMovimientoStock (
    IdDetalleMovimiento INT IDENTITY(1,1) NOT NULL,
    IdMovimiento        INT NOT NULL,
    IdProducto          INT NOT NULL,
    Cantidad            DECIMAL(18,3) NOT NULL,
    StockAnterior       DECIMAL(18,3) NOT NULL,
    StockPosterior      DECIMAL(18,3) NOT NULL,
    CONSTRAINT PK_DetalleMovimientoStock PRIMARY KEY (IdDetalleMovimiento),
    CONSTRAINT FK_DetalleMovimientoStock_Movimientos FOREIGN KEY (IdMovimiento)
        REFERENCES dbo.MovimientosStock (IdMovimiento),
    CONSTRAINT FK_DetalleMovimientoStock_Productos FOREIGN KEY (IdProducto)
        REFERENCES dbo.Productos (IdProducto),
    CONSTRAINT CK_DetalleMovimientoStock_Cantidad CHECK (Cantidad > 0),
    CONSTRAINT CK_DetalleMovimientoStock_StockAnterior CHECK (StockAnterior >= 0),
    CONSTRAINT CK_DetalleMovimientoStock_StockPosterior CHECK (StockPosterior >= 0)
);
GO

CREATE INDEX IX_DetalleMovimientoStock_Producto ON dbo.DetalleMovimientoStock (IdProducto);
GO

/* =========================================================
   5. INGRESOS DE MERCADERÍA
   ========================================================= */

CREATE TABLE dbo.IngresosMercaderia (
    IdIngreso           INT IDENTITY(1,1) NOT NULL,
    IdProveedor         INT NOT NULL,
    IdUsuario           INT NOT NULL,
    IdMovimiento        INT NULL,
    Fecha               DATETIME2(0) NOT NULL CONSTRAINT DF_IngresosMercaderia_Fecha DEFAULT (SYSDATETIME()),
    NumeroComprobante   NVARCHAR(80) NULL,
    Observaciones       NVARCHAR(500) NULL,
    Estado              NVARCHAR(30) NOT NULL CONSTRAINT DF_IngresosMercaderia_Estado DEFAULT (N'Pendiente'),
    CONSTRAINT PK_IngresosMercaderia PRIMARY KEY (IdIngreso),
    CONSTRAINT FK_IngresosMercaderia_Proveedores FOREIGN KEY (IdProveedor)
        REFERENCES dbo.Proveedores (IdProveedor),
    CONSTRAINT FK_IngresosMercaderia_Usuarios FOREIGN KEY (IdUsuario)
        REFERENCES dbo.Usuarios (IdUsuario),
    CONSTRAINT FK_IngresosMercaderia_Movimientos FOREIGN KEY (IdMovimiento)
        REFERENCES dbo.MovimientosStock (IdMovimiento),
    CONSTRAINT CK_IngresosMercaderia_Estado CHECK (Estado IN (N'Pendiente', N'Confirmado', N'Anulado'))
);
GO

CREATE UNIQUE INDEX UX_IngresosMercaderia_Movimiento
    ON dbo.IngresosMercaderia (IdMovimiento)
    WHERE IdMovimiento IS NOT NULL;
GO

CREATE TABLE dbo.DetalleIngresoMercaderia (
    IdDetalleIngreso INT IDENTITY(1,1) NOT NULL,
    IdIngreso        INT NOT NULL,
    IdProducto       INT NOT NULL,
    Cantidad         DECIMAL(18,3) NOT NULL,
    CostoUnitario    DECIMAL(18,2) NOT NULL,
    CONSTRAINT PK_DetalleIngresoMercaderia PRIMARY KEY (IdDetalleIngreso),
    CONSTRAINT FK_DetalleIngresoMercaderia_Ingresos FOREIGN KEY (IdIngreso)
        REFERENCES dbo.IngresosMercaderia (IdIngreso),
    CONSTRAINT FK_DetalleIngresoMercaderia_Productos FOREIGN KEY (IdProducto)
        REFERENCES dbo.Productos (IdProducto),
    CONSTRAINT CK_DetalleIngreso_Cantidad CHECK (Cantidad > 0),
    CONSTRAINT CK_DetalleIngreso_Costo CHECK (CostoUnitario >= 0)
);
GO

CREATE INDEX IX_DetalleIngreso_Producto ON dbo.DetalleIngresoMercaderia (IdProducto);
GO

/* =========================================================
   6. CLIENTES
   ========================================================= */

CREATE TABLE dbo.Clientes (
    IdCliente       INT IDENTITY(1,1) NOT NULL,
    Nombre          NVARCHAR(100) NOT NULL,
    Apellido        NVARCHAR(100) NULL,
    Documento       NVARCHAR(30) NULL,
    Telefono        NVARCHAR(40) NULL,
    Email           NVARCHAR(254) NULL,
    Direccion       NVARCHAR(250) NULL,
    Activo          BIT NOT NULL CONSTRAINT DF_Clientes_Activo DEFAULT (1),
    FechaCreacion   DATETIME2(0) NOT NULL CONSTRAINT DF_Clientes_Fecha DEFAULT (SYSDATETIME()),
    CONSTRAINT PK_Clientes PRIMARY KEY (IdCliente)
);
GO

CREATE UNIQUE INDEX UX_Clientes_Documento
    ON dbo.Clientes (Documento)
    WHERE Documento IS NOT NULL;
GO

/* =========================================================
   7. VENTAS, DETALLES Y PAGOS
   ========================================================= */

CREATE TABLE dbo.FormasPago (
    IdFormaPago     INT IDENTITY(1,1) NOT NULL,
    Nombre          NVARCHAR(80) NOT NULL,
    Activo          BIT NOT NULL CONSTRAINT DF_FormasPago_Activo DEFAULT (1),
    CONSTRAINT PK_FormasPago PRIMARY KEY (IdFormaPago),
    CONSTRAINT UQ_FormasPago_Nombre UNIQUE (Nombre)
);
GO

CREATE TABLE dbo.Ventas (
    IdVenta         INT IDENTITY(1,1) NOT NULL,
    IdCliente       INT NOT NULL,
    IdUsuario       INT NOT NULL,
    IdMovimiento    INT NULL,
    Fecha           DATETIME2(0) NOT NULL CONSTRAINT DF_Ventas_Fecha DEFAULT (SYSDATETIME()),
    Subtotal        DECIMAL(18,2) NOT NULL,
    Descuento       DECIMAL(18,2) NOT NULL CONSTRAINT DF_Ventas_Descuento DEFAULT (0),
    Total           DECIMAL(18,2) NOT NULL,
    Estado          NVARCHAR(30) NOT NULL CONSTRAINT DF_Ventas_Estado DEFAULT (N'Pendiente'),
    CONSTRAINT PK_Ventas PRIMARY KEY (IdVenta),
    CONSTRAINT FK_Ventas_Clientes FOREIGN KEY (IdCliente)
        REFERENCES dbo.Clientes (IdCliente),
    CONSTRAINT FK_Ventas_Usuarios FOREIGN KEY (IdUsuario)
        REFERENCES dbo.Usuarios (IdUsuario),
    CONSTRAINT FK_Ventas_Movimientos FOREIGN KEY (IdMovimiento)
        REFERENCES dbo.MovimientosStock (IdMovimiento),
    CONSTRAINT CK_Ventas_Importes CHECK (
        Subtotal >= 0 AND Descuento >= 0 AND Total >= 0
        AND Descuento <= Subtotal
        AND Total = Subtotal - Descuento
    ),
    CONSTRAINT CK_Ventas_Estado CHECK (Estado IN (N'Pendiente', N'Confirmada', N'Anulada'))
);
GO

CREATE UNIQUE INDEX UX_Ventas_Movimiento
    ON dbo.Ventas (IdMovimiento)
    WHERE IdMovimiento IS NOT NULL;
GO

CREATE INDEX IX_Ventas_Fecha ON dbo.Ventas (Fecha);
CREATE INDEX IX_Ventas_Cliente ON dbo.Ventas (IdCliente);
GO

CREATE TABLE dbo.DetalleVentas (
    IdDetalleVenta  INT IDENTITY(1,1) NOT NULL,
    IdVenta         INT NOT NULL,
    IdProducto      INT NOT NULL,
    Cantidad        DECIMAL(18,3) NOT NULL,
    PrecioUnitario  DECIMAL(18,2) NOT NULL,
    CostoUnitario   DECIMAL(18,2) NOT NULL,
    Subtotal        DECIMAL(18,2) NOT NULL,
    CONSTRAINT PK_DetalleVentas PRIMARY KEY (IdDetalleVenta),
    CONSTRAINT FK_DetalleVentas_Ventas FOREIGN KEY (IdVenta)
        REFERENCES dbo.Ventas (IdVenta),
    CONSTRAINT FK_DetalleVentas_Productos FOREIGN KEY (IdProducto)
        REFERENCES dbo.Productos (IdProducto),
    CONSTRAINT CK_DetalleVentas_Cantidad CHECK (Cantidad > 0),
    CONSTRAINT CK_DetalleVentas_Precios CHECK (PrecioUnitario >= 0 AND CostoUnitario >= 0),
    CONSTRAINT CK_DetalleVentas_Subtotal CHECK (Subtotal >= 0)
);
GO

CREATE INDEX IX_DetalleVentas_Producto ON dbo.DetalleVentas (IdProducto);
GO

CREATE TABLE dbo.DetallePagosVenta (
    IdDetallePago   INT IDENTITY(1,1) NOT NULL,
    IdVenta         INT NOT NULL,
    IdFormaPago     INT NOT NULL,
    Importe         DECIMAL(18,2) NOT NULL,
    CONSTRAINT PK_DetallePagosVenta PRIMARY KEY (IdDetallePago),
    CONSTRAINT FK_DetallePagosVenta_Ventas FOREIGN KEY (IdVenta)
        REFERENCES dbo.Ventas (IdVenta),
    CONSTRAINT FK_DetallePagosVenta_FormasPago FOREIGN KEY (IdFormaPago)
        REFERENCES dbo.FormasPago (IdFormaPago),
    CONSTRAINT CK_DetallePagosVenta_Importe CHECK (Importe > 0)
);
GO

CREATE INDEX IX_DetallePagosVenta_Venta ON dbo.DetallePagosVenta (IdVenta);
GO

/* =========================================================
   8. TABLAS DE AUDITORÍA
   Las auditorías guardan el ID del registro afectado y el
   usuario responsable. Los valores anteriores/nuevos se
   almacenan como texto JSON (NVARCHAR(MAX)).
   ========================================================= */

CREATE TABLE dbo.AuditoriaUsuarios (
    IdAuditoria          BIGINT IDENTITY(1,1) NOT NULL,
    IdRegistroAfectado   INT NOT NULL,
    IdUsuario            INT NULL,
    Accion               NVARCHAR(30) NOT NULL,
    FechaHora            DATETIME2(0) NOT NULL CONSTRAINT DF_AuditoriaUsuarios_Fecha DEFAULT (SYSDATETIME()),
    ValoresAnteriores    NVARCHAR(MAX) NULL,
    ValoresNuevos        NVARCHAR(MAX) NULL,
    Observaciones        NVARCHAR(500) NULL,
    CONSTRAINT PK_AuditoriaUsuarios PRIMARY KEY (IdAuditoria),
    CONSTRAINT FK_AuditoriaUsuarios_Usuario FOREIGN KEY (IdUsuario)
        REFERENCES dbo.Usuarios (IdUsuario)
);
GO

CREATE TABLE dbo.AuditoriaAccesos (
    IdAuditoria      BIGINT IDENTITY(1,1) NOT NULL,
    IdUsuario        INT NULL,
    TipoAcceso       NVARCHAR(20) NOT NULL,
    FechaHora        DATETIME2(0) NOT NULL CONSTRAINT DF_AuditoriaAccesos_Fecha DEFAULT (SYSDATETIME()),
    Resultado        NVARCHAR(30) NOT NULL,
    Observaciones    NVARCHAR(500) NULL,
    CONSTRAINT PK_AuditoriaAccesos PRIMARY KEY (IdAuditoria),
    CONSTRAINT FK_AuditoriaAccesos_Usuarios FOREIGN KEY (IdUsuario)
        REFERENCES dbo.Usuarios (IdUsuario),
    CONSTRAINT CK_AuditoriaAccesos_Tipo CHECK (TipoAcceso IN (N'Login', N'Logout')),
    CONSTRAINT CK_AuditoriaAccesos_Resultado CHECK (Resultado IN (N'Exitoso', N'Fallido'))
);
GO

CREATE TABLE dbo.AuditoriaRoles (
    IdAuditoria          BIGINT IDENTITY(1,1) NOT NULL,
    IdRegistroAfectado   INT NOT NULL,
    IdUsuario            INT NULL,
    Accion               NVARCHAR(30) NOT NULL,
    FechaHora            DATETIME2(0) NOT NULL CONSTRAINT DF_AuditoriaRoles_Fecha DEFAULT (SYSDATETIME()),
    ValoresAnteriores    NVARCHAR(MAX) NULL,
    ValoresNuevos        NVARCHAR(MAX) NULL,
    Observaciones        NVARCHAR(500) NULL,
    CONSTRAINT PK_AuditoriaRoles PRIMARY KEY (IdAuditoria),
    CONSTRAINT FK_AuditoriaRoles_Usuarios FOREIGN KEY (IdUsuario)
        REFERENCES dbo.Usuarios (IdUsuario)
);
GO

CREATE TABLE dbo.AuditoriaProductos (
    IdAuditoria          BIGINT IDENTITY(1,1) NOT NULL,
    IdRegistroAfectado   INT NOT NULL,
    IdUsuario            INT NULL,
    Accion               NVARCHAR(30) NOT NULL,
    FechaHora            DATETIME2(0) NOT NULL CONSTRAINT DF_AuditoriaProductos_Fecha DEFAULT (SYSDATETIME()),
    ValoresAnteriores    NVARCHAR(MAX) NULL,
    ValoresNuevos        NVARCHAR(MAX) NULL,
    Observaciones        NVARCHAR(500) NULL,
    CONSTRAINT PK_AuditoriaProductos PRIMARY KEY (IdAuditoria),
    CONSTRAINT FK_AuditoriaProductos_Usuarios FOREIGN KEY (IdUsuario)
        REFERENCES dbo.Usuarios (IdUsuario)
);
GO

CREATE TABLE dbo.AuditoriaCategorias (
    IdAuditoria          BIGINT IDENTITY(1,1) NOT NULL,
    IdRegistroAfectado   INT NOT NULL,
    IdUsuario            INT NULL,
    Accion               NVARCHAR(30) NOT NULL,
    FechaHora            DATETIME2(0) NOT NULL CONSTRAINT DF_AuditoriaCategorias_Fecha DEFAULT (SYSDATETIME()),
    ValoresAnteriores    NVARCHAR(MAX) NULL,
    ValoresNuevos        NVARCHAR(MAX) NULL,
    Observaciones        NVARCHAR(500) NULL,
    CONSTRAINT PK_AuditoriaCategorias PRIMARY KEY (IdAuditoria),
    CONSTRAINT FK_AuditoriaCategorias_Usuarios FOREIGN KEY (IdUsuario)
        REFERENCES dbo.Usuarios (IdUsuario)
);
GO

CREATE TABLE dbo.AuditoriaProveedores (
    IdAuditoria          BIGINT IDENTITY(1,1) NOT NULL,
    IdRegistroAfectado   INT NOT NULL,
    IdUsuario            INT NULL,
    Accion               NVARCHAR(30) NOT NULL,
    FechaHora            DATETIME2(0) NOT NULL CONSTRAINT DF_AuditoriaProveedores_Fecha DEFAULT (SYSDATETIME()),
    ValoresAnteriores    NVARCHAR(MAX) NULL,
    ValoresNuevos        NVARCHAR(MAX) NULL,
    Observaciones        NVARCHAR(500) NULL,
    CONSTRAINT PK_AuditoriaProveedores PRIMARY KEY (IdAuditoria),
    CONSTRAINT FK_AuditoriaProveedores_Usuarios FOREIGN KEY (IdUsuario)
        REFERENCES dbo.Usuarios (IdUsuario)
);
GO

CREATE TABLE dbo.AuditoriaIngresosMercaderia (
    IdAuditoria          BIGINT IDENTITY(1,1) NOT NULL,
    IdRegistroAfectado   INT NOT NULL,
    IdUsuario            INT NULL,
    Accion               NVARCHAR(30) NOT NULL,
    FechaHora            DATETIME2(0) NOT NULL CONSTRAINT DF_AuditoriaIngresos_Fecha DEFAULT (SYSDATETIME()),
    ValoresAnteriores    NVARCHAR(MAX) NULL,
    ValoresNuevos        NVARCHAR(MAX) NULL,
    Observaciones        NVARCHAR(500) NULL,
    CONSTRAINT PK_AuditoriaIngresosMercaderia PRIMARY KEY (IdAuditoria),
    CONSTRAINT FK_AuditoriaIngresos_Usuarios FOREIGN KEY (IdUsuario)
        REFERENCES dbo.Usuarios (IdUsuario)
);
GO

CREATE TABLE dbo.AuditoriaMovimientosStock (
    IdAuditoria          BIGINT IDENTITY(1,1) NOT NULL,
    IdRegistroAfectado   INT NOT NULL,
    IdUsuario            INT NULL,
    Accion               NVARCHAR(30) NOT NULL,
    FechaHora            DATETIME2(0) NOT NULL CONSTRAINT DF_AuditoriaMovimientos_Fecha DEFAULT (SYSDATETIME()),
    ValoresAnteriores    NVARCHAR(MAX) NULL,
    ValoresNuevos        NVARCHAR(MAX) NULL,
    Observaciones        NVARCHAR(500) NULL,
    CONSTRAINT PK_AuditoriaMovimientosStock PRIMARY KEY (IdAuditoria),
    CONSTRAINT FK_AuditoriaMovimientos_Usuarios FOREIGN KEY (IdUsuario)
        REFERENCES dbo.Usuarios (IdUsuario)
);
GO

CREATE TABLE dbo.AuditoriaClientes (
    IdAuditoria          BIGINT IDENTITY(1,1) NOT NULL,
    IdRegistroAfectado   INT NOT NULL,
    IdUsuario            INT NULL,
    Accion               NVARCHAR(30) NOT NULL,
    FechaHora            DATETIME2(0) NOT NULL CONSTRAINT DF_AuditoriaClientes_Fecha DEFAULT (SYSDATETIME()),
    ValoresAnteriores    NVARCHAR(MAX) NULL,
    ValoresNuevos        NVARCHAR(MAX) NULL,
    Observaciones        NVARCHAR(500) NULL,
    CONSTRAINT PK_AuditoriaClientes PRIMARY KEY (IdAuditoria),
    CONSTRAINT FK_AuditoriaClientes_Usuarios FOREIGN KEY (IdUsuario)
        REFERENCES dbo.Usuarios (IdUsuario)
);
GO

CREATE TABLE dbo.AuditoriaVentas (
    IdAuditoria          BIGINT IDENTITY(1,1) NOT NULL,
    IdRegistroAfectado   INT NOT NULL,
    IdUsuario            INT NULL,
    Accion               NVARCHAR(30) NOT NULL,
    FechaHora            DATETIME2(0) NOT NULL CONSTRAINT DF_AuditoriaVentas_Fecha DEFAULT (SYSDATETIME()),
    ValoresAnteriores    NVARCHAR(MAX) NULL,
    ValoresNuevos        NVARCHAR(MAX) NULL,
    Observaciones        NVARCHAR(500) NULL,
    CONSTRAINT PK_AuditoriaVentas PRIMARY KEY (IdAuditoria),
    CONSTRAINT FK_AuditoriaVentas_Usuarios FOREIGN KEY (IdUsuario)
        REFERENCES dbo.Usuarios (IdUsuario)
);
GO

CREATE TABLE dbo.AuditoriaDetalleVentas (
    IdAuditoria          BIGINT IDENTITY(1,1) NOT NULL,
    IdRegistroAfectado   INT NOT NULL,
    IdUsuario            INT NULL,
    Accion               NVARCHAR(30) NOT NULL,
    FechaHora            DATETIME2(0) NOT NULL CONSTRAINT DF_AuditoriaDetalleVentas_Fecha DEFAULT (SYSDATETIME()),
    ValoresAnteriores    NVARCHAR(MAX) NULL,
    ValoresNuevos        NVARCHAR(MAX) NULL,
    Observaciones        NVARCHAR(500) NULL,
    CONSTRAINT PK_AuditoriaDetalleVentas PRIMARY KEY (IdAuditoria),
    CONSTRAINT FK_AuditoriaDetalleVentas_Usuarios FOREIGN KEY (IdUsuario)
        REFERENCES dbo.Usuarios (IdUsuario)
);
GO

/* =========================================================
   FIN DEL SCRIPT
   Total: 30 tablas.
   No se insertan registros ni datos de ejemplo.
   ========================================================= */

PRINT N'Base de datos YerbisStock y sus 30 tablas creadas correctamente.';
GO
