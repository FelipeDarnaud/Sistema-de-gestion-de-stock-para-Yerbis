using System.Collections.Generic;
using System.Linq;

namespace dominio.Entidades.Ventas
{
    public interface IComponenteVenta
    {
        decimal Subtotal { get; }
    }

    // Composite: un grupo suma los subtotales de sus detalles o subgrupos
    // usando la misma interfaz que usa cada linea de venta.
    public sealed class GrupoDetallesVenta : IComponenteVenta
    {
        private readonly List<IComponenteVenta> componentes;

        public GrupoDetallesVenta(IEnumerable<IComponenteVenta> componentes)
        {
            this.componentes = componentes.ToList();
        }

        public decimal Subtotal => componentes.Sum(componente => componente.Subtotal);
    }
}
