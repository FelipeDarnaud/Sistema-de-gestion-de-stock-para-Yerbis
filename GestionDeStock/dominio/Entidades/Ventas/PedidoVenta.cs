using System;

namespace dominio.Entidades.Ventas
{
    public enum EtapaPedido { Preparacion, Armado, Entregado }

    public class PedidoVenta
    {
        public int IdVenta { get; set; }
        public int IdCliente { get; set; }
        public int IdFormaPago { get; set; }
        public int Revision { get; set; }
        public decimal PorcentajeDescuento { get; set; }
        public string Cliente { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Cobrado { get; set; }
        public decimal Total { get; set; }
        public EtapaPedido Etapa { get; set; }
        public bool Pagado { get; set; }
        public bool Envio { get; set; }
        public string FormaPago { get; set; }
        public string Localidad { get; set; }
        public string Direccion { get; set; }
        public string Telefono { get; set; }
        public string Horario { get; set; }
        public string Observaciones { get; set; }
    }
}
