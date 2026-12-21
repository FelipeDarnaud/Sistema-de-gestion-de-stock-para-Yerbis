using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using dominio.Entidades.Ventas;
using negocio.Acceso_a_datos;

namespace negocio.Servicios.Ventas
{
    public class PedidoVentaService
    {
        public static readonly IReadOnlyList<string> Localidades = Array.AsReadOnly(new[] {
            "Rosario", "Funes", "Roldán", "Pérez", "Zavalla", "Soldini", "Ibarlucea", "Granadero Baigorria",
            "Capitán Bermúdez", "Fray Luis Beltrán", "San Lorenzo", "Puerto General San Martín",
            "Villa Gobernador Gálvez", "Alvear", "Pueblo Esther", "General Lagos", "Arroyo Seco"
        });

        public int Guardar(Guid token, int cliente, int usuario, int pago, decimal descuento,
            PedidoVenta pedido, IEnumerable<DetalleVenta> detalles, int? editarId = null)
        {
            if (string.IsNullOrWhiteSpace(pedido.Telefono))
                throw new ArgumentException("Ingresá un teléfono para el pedido.");
            if (pedido.Envio && (!Localidades.Contains(pedido.Localidad) ||
                string.IsNullOrWhiteSpace(pedido.Direccion) || string.IsNullOrWhiteSpace(pedido.Horario)))
                throw new ArgumentException("Para un envío, completá localidad, dirección y horarios de recepción.");
            if (pedido.Fecha < new DateTime(1900, 1, 1) || pedido.Fecha.Year >= 9999)
                throw new ArgumentException("Ingresá una fecha de venta válida.");

            var items = new XElement("items", detalles.Select(d => new XElement("item",
                new XAttribute("id", d.IdProducto), new XAttribute("cantidad", d.Cantidad),
                new XAttribute("precio", d.PrecioUnitario))));
            using (var datos = new AccesoDatos())
            {
                datos.setearConsulta(@"EXEC dbo.Yerbis_GuardarPedido @Token,@Cliente,@Usuario,@FormaPago,
                    @Fecha,@Descuento,@Pagado,@Envio,@Localidad,@Direccion,@Telefono,@Horario,@Observaciones,@Detalles,@EditarId,@Revision");
                datos.setearParametro("@Token", token);
                datos.setearParametro("@Cliente", cliente);
                datos.setearParametro("@Usuario", usuario);
                datos.setearParametro("@FormaPago", pago);
                datos.setearParametro("@Fecha", pedido.Fecha);
                datos.setearParametro("@Descuento", descuento);
                datos.setearParametro("@Pagado", pedido.Pagado);
                datos.setearParametro("@Envio", pedido.Envio);
                datos.setearParametro("@Localidad", pedido.Envio ? pedido.Localidad : null);
                datos.setearParametro("@Direccion", pedido.Envio ? pedido.Direccion : null);
                datos.setearParametro("@Telefono", pedido.Telefono);
                datos.setearParametro("@Horario", pedido.Envio ? pedido.Horario : null);
                datos.setearParametro("@Observaciones", pedido.Observaciones);
                datos.setearParametro("@Detalles", items.ToString(SaveOptions.DisableFormatting));
                datos.setearParametro("@EditarId", editarId);
                datos.setearParametro("@Revision", editarId.HasValue ? (int?)pedido.Revision : null);
                return Convert.ToInt32(datos.ejecutarEscalar());
            }
        }

        public IReadOnlyList<int> AbiertosSinPagar(int cliente)
        {
            var pedidos = new List<int>();
            using (var datos = new AccesoDatos())
            {
                datos.setearConsulta(@"SELECT v.IdVenta FROM dbo.Ventas v
                    LEFT JOIN dbo.PedidosVenta p ON p.IdVenta=v.IdVenta
                    WHERE v.IdCliente=@Cliente AND v.Total>0 AND
                    ((p.Etapa<2 AND p.Pagado=0) OR (p.IdVenta IS NULL AND v.Estado=N'Pendiente'
                    AND v.Total > (SELECT COALESCE(SUM(d.Importe),0) FROM dbo.DetallePagosVenta d WHERE d.IdVenta=v.IdVenta)))
                    ORDER BY v.IdVenta");
                datos.setearParametro("@Cliente", cliente);
                datos.ejecutarLectura();
                while (datos.Lector.Read()) pedidos.Add(datos.Lector.GetInt32(0));
            }
            return pedidos;
        }

        public List<PedidoVenta> Listar(int? id = null)
        {
            var pedidos = new List<PedidoVenta>();
            using (var datos = new AccesoDatos())
            {
                datos.setearConsulta(@"SELECT p.IdVenta, CONCAT(c.Nombre,N' ',c.Apellido), v.Fecha, v.Total, p.Etapa,
                    p.Pagado,p.Envio,f.Nombre,p.Localidad,p.Direccion,p.Telefono,p.Horario,p.Observaciones,
                    v.IdCliente,p.IdFormaPago,p.Revision,COALESCE(p.PorcentajeDescuento,
                    CONVERT(decimal(5,2),v.Descuento*100/NULLIF(v.Subtotal,0)),0),
                    COALESCE((SELECT SUM(d.Importe) FROM dbo.DetallePagosVenta d WHERE d.IdVenta=v.IdVenta),0)
                    FROM dbo.PedidosVenta p JOIN dbo.Ventas v ON v.IdVenta=p.IdVenta
                    JOIN dbo.Clientes c ON c.IdCliente=v.IdCliente JOIN dbo.FormasPago f ON f.IdFormaPago=p.IdFormaPago
                    WHERE v.Estado<>N'Anulada' AND (@Id IS NULL OR p.IdVenta=@Id) ORDER BY p.IdVenta");
                datos.setearParametro("@Id", id);
                datos.ejecutarLectura();
                var r = datos.Lector;
                while (r.Read())
                    pedidos.Add(new PedidoVenta {
                        IdVenta=r.GetInt32(0), Cliente=r.GetString(1), Fecha=r.GetDateTime(2), Total=r.GetDecimal(3),
                        Etapa=(EtapaPedido)r.GetByte(4), Pagado=r.GetBoolean(5), Envio=r.GetBoolean(6), FormaPago=r.GetString(7),
                        Localidad=Convert.ToString(r.GetValue(8)), Direccion=Convert.ToString(r.GetValue(9)),
                        Telefono=r.GetString(10), Horario=Convert.ToString(r.GetValue(11)), Observaciones=Convert.ToString(r.GetValue(12)), IdCliente=r.GetInt32(13), IdFormaPago=r.GetInt32(14),
                        Revision=r.GetInt32(15), PorcentajeDescuento=r.GetDecimal(16), Cobrado=r.GetDecimal(17)
                    });
            }
            return pedidos;
        }

        public void Actualizar(int id, int usuario, string accion, int? revisionEsperada = null)
        {
            using (var datos = new AccesoDatos())
            {
                datos.setearConsulta("EXEC dbo.Yerbis_ActualizarPedido @Id,@Usuario,@Accion,@RevisionEsperada");
                datos.setearParametro("@Id", id);
                datos.setearParametro("@Usuario", usuario);
                datos.setearParametro("@Accion", accion);
                datos.setearParametro("@RevisionEsperada", revisionEsperada);
                datos.ejecutarAccion();
            }
        }
    }
}
