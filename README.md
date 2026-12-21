# YerbisStock

Sistema web de gestión de stock y ventas para Yerbis. Permite registrar entradas, ajustes y ventas, y consultar cómo cambian las existencias a partir de esas operaciones.

## Funcionalidades

- **Stock.** Catálogo de productos y proveedores, ajustes, movimientos y compras en camino. Las unidades se suman al confirmar la recepción. El panel muestra el stock actual y la proyección según los pedidos abiertos.
- **Ventas.** Búsqueda y alta rápida de clientes, carrito, pedidos en preparación, armado, envío o retiro. El stock se descuenta al armar. El sistema permite registrar cobros manuales en efectivo o transferencia.
- **Paneles.** Rangos de fechas configurables y visualizaciones de torta, barras, columnas y valores numéricos.
- **Seguridad.** Inicio y cierre de sesión, usuarios, permisos por módulo y acción, auditoría de accesos y copias de seguridad.

## Estructura

La solución está en [GestionDeStock/GestionDeStock.sln](GestionDeStock/GestionDeStock.sln).

| Proyecto | Responsabilidad |
| --- | --- |
| GestionDeStock | Páginas ASP.NET Web Forms y control de acceso |
| dominio | Entidades del sistema |
| negocio | Servicios, validaciones y acceso a SQL Server |

## Puesta en marcha local

1. En Windows, instalá Visual Studio 2022 con la carga **Desarrollo de ASP.NET y web** y el paquete de destino de **.NET Framework 4.8**. Instalá SQL Server 2022 Express y, si querés ejecutar los scripts desde una interfaz gráfica, SQL Server Management Studio.
2. En una instancia de prueba, ejecutá [01-Esquema.sql](BaseDeDatos/01-Esquema.sql) y [02-Datos-Iniciales.sql](BaseDeDatos/02-Datos-Iniciales.sql), en ese orden, para una instalación nueva. Con la base **YerbisStock** seleccionada, ejecutá [MigrarGrupos.sql](GestionDeStock/GestionDeStock/Administracion/MigrarGrupos.sql).
   En la misma base, ejecutá [MigrarPermisosAtomicos.sql](GestionDeStock/GestionDeStock/Administracion/MigrarPermisosAtomicos.sql) después de MigrarGrupos.sql. Ejecutá también [MigrarPedidos.sql](GestionDeStock/GestionDeStock/Ventas/MigrarPedidos.sql) y [MigrarPedidosStock.sql](GestionDeStock/GestionDeStock/Paginas/MigrarPedidosStock.sql).
3. La conexión predeterminada usa la instancia local `.\SQLEXPRESS` y autenticación de Windows. Para otra instancia, configurá la variable de entorno `YERBIS_SQL_CONNECTION` para el proceso que ejecuta el sitio y para la consola que configura el administrador.
4. Abrí la solución, restaurá los paquetes NuGet y compilá.
5. Desde la raíz del repositorio, ejecutá el siguiente comando con **Windows PowerShell** para definir la contraseña inicial del usuario `admin`. El script te la pide en la consola.

   ```powershell
   powershell.exe -File .\GestionDeStock\GestionDeStock\Administracion\ConfigurarAdmin.ps1
   ```

6. Iniciá **GestionDeStock** con IIS Express desde Visual Studio e ingresá como `admin`. Para probar el circuito completo, creá un proveedor y un producto, guardá una compra y marcala como recibida desde Stock → Pedidos. Registrá una venta y marcala como armada desde Ventas → Pedidos. Podés comprobar el resultado en Movimientos y en Historial de ventas.

Los datos iniciales incluyen grupos, tipos de movimiento y medios de pago. El catálogo y el historial se cargan desde la aplicación.

## Copias de seguridad

La aplicación guarda los archivos .bak en la carpeta Backups del repositorio por defecto. Si SQL Server no puede escribir allí, configurá la variable de entorno `YERBIS_BACKUP_DIR` en el proceso del sitio con una ruta absoluta fuera de la carpeta web. La cuenta que ejecuta SQL Server necesita permiso de escritura en esa ubicación, y la cuenta del sitio necesita acceso a la carpeta. Cerrá y volvé a iniciar Visual Studio si configuraste la variable después de abrirlo.
