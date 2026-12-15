using dominio.Entidades.Ventas;
using negocio.Acceso_a_datos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace negocio.Repositorios.Ventas
{
    public class VentaRepository
    {
        public List<Venta> Listar()
        {
            List<Venta> lista = new List<Venta>();

            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    "SELECT IdVenta, IdCliente, IdUsuario, IdMovimiento, " +
                    "Fecha, Subtotal, Descuento, Total, Estado " +
                    "FROM Ventas ORDER BY Fecha DESC");

                datos.ejecutarLectura();

                while (datos.Lector.Read())
                {
                    lista.Add(MapearVenta(datos.Lector));
                }
            }

            return lista;
        }

        public Venta ObtenerPorId(int id)
        {
            Venta venta = null;

            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    "SELECT IdVenta, IdCliente, IdUsuario, IdMovimiento, " +
                    "Fecha, Subtotal, Descuento, Total, Estado " +
                    "FROM Ventas WHERE IdVenta = @Id");

                datos.setearParametro("@Id", id);
                datos.ejecutarLectura();

                if (datos.Lector.Read())
                {
                    venta = MapearVenta(datos.Lector);
                }
            }

            return venta;
        }

        public int Agregar(Venta venta)
        {
            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    "INSERT INTO Ventas " +
                    "(IdCliente, IdUsuario, Subtotal, Descuento, Total) " +
                    "OUTPUT INSERTED.IdVenta " +
                    "VALUES (@IdCliente, @IdUsuario, 0, 0, 0)");

                datos.setearParametro("@IdCliente", venta.IdCliente);
                datos.setearParametro("@IdUsuario", venta.IdUsuario);

                object resultado = datos.ejecutarEscalar();

                return Convert.ToInt32(resultado);
            }
        }

        public void ModificarCliente(int idVenta, int idCliente)
        {
            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    "UPDATE Ventas SET IdCliente = @IdCliente " +
                    "WHERE IdVenta = @IdVenta " +
                    "AND Estado = N'Pendiente'");

                datos.setearParametro("@IdCliente", idCliente);
                datos.setearParametro("@IdVenta", idVenta);

                datos.ejecutarAccion();
            }
        }

        private Venta MapearVenta(IDataRecord registro)
        {
            Venta venta = new Venta();

            venta.IdVenta =
                Convert.ToInt32(registro["IdVenta"]);

            venta.IdCliente =
                Convert.ToInt32(registro["IdCliente"]);

            venta.IdUsuario =
                Convert.ToInt32(registro["IdUsuario"]);

            venta.IdMovimiento =
                registro["IdMovimiento"] == DBNull.Value
                    ? (int?)null
                    : Convert.ToInt32(registro["IdMovimiento"]);

            venta.Fecha =
                Convert.ToDateTime(registro["Fecha"]);

            venta.Subtotal =
                Convert.ToDecimal(registro["Subtotal"]);

            venta.Descuento =
                Convert.ToDecimal(registro["Descuento"]);

            venta.Total =
                Convert.ToDecimal(registro["Total"]);

            venta.Estado =
                Convert.ToString(registro["Estado"]);

            return venta;
        }

        // Tres conjuntos de resultados evitan una consulta por cada venta del historial.
        public List<Venta> ListarConDetalles()
        {
            var ventas = new List<Venta>();
            using (var datos = new AccesoDatos())
            {
                datos.setearConsulta(@"
SELECT IdVenta, IdCliente, IdUsuario, IdMovimiento, Fecha, Subtotal, Descuento, Total, Estado FROM Ventas ORDER BY Fecha DESC, IdVenta DESC;
SELECT IdDetalleVenta, IdVenta, IdProducto, Cantidad, PrecioUnitario, CostoUnitario, Subtotal FROM DetalleVentas;
SELECT IdDetallePago, IdVenta, IdFormaPago, Importe FROM DetallePagosVenta;");
                datos.ejecutarLectura();
                while (datos.Lector.Read()) ventas.Add(MapearVenta(datos.Lector));
                var indice = ventas.ToDictionary(v => v.IdVenta);
                datos.Lector.NextResult();
                while (datos.Lector.Read())
                {
                    var r = datos.Lector;
                    int id = Convert.ToInt32(r["IdVenta"]);
                    if (indice.ContainsKey(id)) indice[id].Detalles.Add(new DetalleVenta(
                        Convert.ToInt32(r["IdDetalleVenta"]), id, Convert.ToInt32(r["IdProducto"]),
                        Convert.ToDecimal(r["Cantidad"]), Convert.ToDecimal(r["PrecioUnitario"]),
                        Convert.ToDecimal(r["CostoUnitario"]), Convert.ToDecimal(r["Subtotal"])));
                }
                datos.Lector.NextResult();
                while (datos.Lector.Read())
                {
                    var r = datos.Lector;
                    int id = Convert.ToInt32(r["IdVenta"]);
                    if (indice.ContainsKey(id)) indice[id].Pagos.Add(new DetallePagoVenta(
                        Convert.ToInt32(r["IdDetallePago"]), id, Convert.ToInt32(r["IdFormaPago"]), Convert.ToDecimal(r["Importe"])));
                }
            }
            return ventas;
        }

        public int RegistrarConfirmada(Venta venta, List<DetalleVenta> detalles,
            int idFormaPago, decimal porcentajeDescuento, string observaciones)
        {
            var xml = new System.Xml.Linq.XElement("detalles", detalles.Select(d =>
                new System.Xml.Linq.XElement("d", new System.Xml.Linq.XAttribute("producto", d.IdProducto),
                    new System.Xml.Linq.XAttribute("cantidad", d.Cantidad), new System.Xml.Linq.XAttribute("precio", d.PrecioUnitario))));
            using (var datos = new AccesoDatos())
            {
                datos.setearConsulta(@"
SET XACT_ABORT ON;
BEGIN TRY
    BEGIN TRANSACTION;
    DECLARE @Filas TABLE (IdProducto INT PRIMARY KEY, Cantidad DECIMAL(18,3), PrecioEsperado DECIMAL(18,2),
        Precio DECIMAL(18,2), Costo DECIMAL(18,2), Subtotal DECIMAL(18,2));
    DECLARE @Xml XML = CONVERT(XML, @Detalles), @Id INT, @Movimiento INT, @Tipo INT, @CantidadProductos INT;
    DECLARE @Subtotal DECIMAL(18,2), @Descuento DECIMAL(18,2), @Total DECIMAL(18,2);
    IF @Porcentaje < 0 OR @Porcentaje > 100 THROW 50101, N'El descuento no es válido.', 1;
    IF NOT EXISTS (SELECT 1 FROM Clientes WITH (HOLDLOCK) WHERE IdCliente = @Cliente AND Activo = 1)
        THROW 50102, N'El cliente no existe o está inactivo.', 1;
    IF NOT EXISTS (SELECT 1 FROM Usuarios WITH (HOLDLOCK) WHERE IdUsuario = @Usuario AND Activo = 1)
        THROW 50103, N'El responsable no existe o está inactivo.', 1;
    IF NOT EXISTS (SELECT 1 FROM FormasPago WITH (HOLDLOCK) WHERE IdFormaPago = @FormaPago AND Activo = 1)
        THROW 50104, N'La forma de pago no existe o está inactiva.', 1;
    SELECT @Tipo = IdTipoMovimiento FROM TiposMovimiento WHERE Nombre = N'Salida por venta';
    IF @Tipo IS NULL THROW 50105, N'No está configurado el movimiento Salida por venta.', 1;
    INSERT INTO @Filas (IdProducto, Cantidad, PrecioEsperado)
    SELECT d.value('@producto','int'), d.value('@cantidad','decimal(18,3)'), d.value('@precio','decimal(18,2)')
    FROM @Xml.nodes('/detalles/d') AS x(d);
    IF NOT EXISTS (SELECT 1 FROM @Filas) OR EXISTS (SELECT 1 FROM @Filas WHERE Cantidad <= 0)
        THROW 50106, N'La venta debe contener productos con cantidades positivas.', 1;
    SELECT @CantidadProductos = COUNT(*) FROM Productos p WITH (UPDLOCK, HOLDLOCK) JOIN @Filas d ON p.IdProducto = d.IdProducto WHERE p.Activo = 1;
    IF @CantidadProductos <> (SELECT COUNT(*) FROM @Filas) THROW 50107, N'Un producto no existe o está inactivo.', 1;
    IF EXISTS (SELECT 1 FROM Productos p JOIN @Filas d ON p.IdProducto = d.IdProducto WHERE p.StockActual < d.Cantidad)
        THROW 50108, N'El stock disponible cambió o no alcanza para completar la venta. Revisá las cantidades.', 1;
    IF EXISTS (SELECT 1 FROM Productos p JOIN @Filas d ON p.IdProducto = d.IdProducto WHERE p.PrecioVentaActual <> d.PrecioEsperado)
        THROW 50109, N'Cambió el precio de un producto. Actualizá los precios del carrito y revisá el total antes de confirmar.', 1;
    UPDATE d SET Precio = p.PrecioVentaActual, Costo = p.CostoActual,
        Subtotal = ROUND(d.Cantidad * p.PrecioVentaActual, 2) FROM @Filas d JOIN Productos p ON p.IdProducto = d.IdProducto;
    SELECT @Subtotal = SUM(Subtotal) FROM @Filas;
    SET @Descuento = ROUND(@Subtotal * @Porcentaje / 100, 2);
    SET @Total = @Subtotal - @Descuento;
    INSERT INTO Ventas (IdCliente, IdUsuario, Subtotal, Descuento, Total, Estado)
    VALUES (@Cliente, @Usuario, @Subtotal, @Descuento, @Total, N'Pendiente');
    SET @Id = CONVERT(INT, SCOPE_IDENTITY());
    INSERT INTO DetalleVentas (IdVenta, IdProducto, Cantidad, PrecioUnitario, CostoUnitario, Subtotal)
    SELECT @Id, IdProducto, Cantidad, Precio, Costo, Subtotal FROM @Filas;
    IF @Total > 0
        INSERT INTO DetallePagosVenta (IdVenta, IdFormaPago, Importe) VALUES (@Id, @FormaPago, @Total);
    INSERT INTO MovimientosStock (IdTipoMovimiento, IdUsuario, Motivo, Observaciones, Estado)
    VALUES (@Tipo, @Usuario, N'Venta #' + CONVERT(NVARCHAR(20), @Id), @Observaciones, N'Confirmado');
    SET @Movimiento = CONVERT(INT, SCOPE_IDENTITY());
    INSERT INTO DetalleMovimientoStock (IdMovimiento, IdProducto, Cantidad, StockAnterior, StockPosterior)
    SELECT @Movimiento, p.IdProducto, d.Cantidad, p.StockActual, p.StockActual - d.Cantidad
    FROM Productos p JOIN @Filas d ON p.IdProducto = d.IdProducto;
    UPDATE p SET StockActual = p.StockActual - d.Cantidad FROM Productos p JOIN @Filas d ON p.IdProducto = d.IdProducto;
    UPDATE Ventas SET IdMovimiento = @Movimiento, Estado = N'Confirmada' WHERE IdVenta = @Id;
    COMMIT TRANSACTION;
    SELECT @Id;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;");
                datos.setearParametro("@Cliente", venta.IdCliente);
                datos.setearParametro("@Usuario", venta.IdUsuario);
                datos.setearParametro("@FormaPago", idFormaPago);
                datos.setearParametro("@Porcentaje", porcentajeDescuento);
                datos.setearParametro("@Observaciones", observaciones);
                datos.setearParametro("@Detalles", xml.ToString());
                return Convert.ToInt32(datos.ejecutarEscalar());
            }
        }

    }
}
