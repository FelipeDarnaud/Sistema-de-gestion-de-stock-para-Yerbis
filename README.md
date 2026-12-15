# YerbisStock

Sistema web de gestión de stock y ventas para Yerbis. Permite registrar entradas, ajustes y ventas, y consultar cómo cambian las existencias a partir de esas operaciones.

## Funcionalidades

- **Stock.** Panel de existencias, gestión de productos y proveedores, registro de ingresos de mercadería y ajustes, y consulta del historial de movimientos.
- **Ventas.** Panel de ventas, registro con búsqueda y alta rápida de clientes, y consulta de ventas anteriores con sus productos y pagos.
- **Seguridad.** Inicio y cierre de sesión, gestión de usuarios y grupos, asignación de permisos y auditoría de accesos. Un administrador puede generar una contraseña temporal que el usuario debe cambiar al ingresar.

## Estructura

La solución está en [GestionDeStock/GestionDeStock.sln](GestionDeStock/GestionDeStock.sln).

| Proyecto | Responsabilidad |
| --- | --- |
| GestionDeStock | Páginas ASP.NET Web Forms y control de acceso |
| dominio | Entidades del sistema |
| negocio | Servicios, validaciones y acceso a SQL Server |

## Puesta en marcha local

1. En Windows, instalá Visual Studio 2022 con la carga **Desarrollo de ASP.NET y web** y el paquete de destino de **.NET Framework 4.8**. Instalá SQL Server Express y, si querés ejecutar los scripts desde una interfaz gráfica, SQL Server Management Studio.
2. En una instancia de prueba, ejecutá [01-Esquema.sql](BaseDeDatos/01-Esquema.sql) y [02-Datos-Iniciales.sql](BaseDeDatos/02-Datos-Iniciales.sql), en ese orden, para una instalación nueva. Con la base **YerbisStock** seleccionada, ejecutá [MigrarGrupos.sql](GestionDeStock/GestionDeStock/Administracion/MigrarGrupos.sql).
3. La conexión predeterminada usa la instancia local `.\SQLEXPRESS` y autenticación de Windows. Para otra instancia, configurá la variable de entorno `YERBIS_SQL_CONNECTION` para el proceso que ejecuta el sitio y para la consola que configura el administrador.
4. Abrí la solución, restaurá los paquetes NuGet y compilá.
5. Desde la raíz del repositorio, ejecutá el siguiente comando con **Windows PowerShell** para definir la contraseña inicial del usuario `admin`. El script te la pide en la consola.

   ```powershell
   powershell.exe -File .\GestionDeStock\GestionDeStock\Administracion\ConfigurarAdmin.ps1
   ```

6. Iniciá **GestionDeStock** con IIS Express desde Visual Studio e ingresá como `admin`. Para probar el circuito completo, creá un proveedor y un producto, confirmá un ingreso y registrá una venta. Podés comprobar el resultado en Movimientos y en Historial de ventas.

Los datos iniciales incluyen grupos, tipos de movimiento y medios de pago. El catálogo y el historial se cargan desde la aplicación.
