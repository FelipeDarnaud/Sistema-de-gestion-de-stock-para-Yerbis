using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dominio.Entidades.Stock
{
    public class TipoMovimiento
    {
        public int IdTipoMovimiento { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }

        // Relaciones
        public List<MovimientoStock> Movimientos { get; set; }

        public TipoMovimiento()
        {
            Nombre = string.Empty;
            Descripcion = null;
            Movimientos = new List<MovimientoStock>();
        }

        // Constructor completo
        public TipoMovimiento(int idTipoMovimiento,
            string nombre, string descripcion)
        {
            IdTipoMovimiento = idTipoMovimiento;
            Nombre = nombre;
            Descripcion = descripcion;

            Movimientos = new List<MovimientoStock>();
        }

        // Constructor para crear un tipo de movimiento
        public TipoMovimiento(string nombre, string descripcion)
        {
            Nombre = nombre;
            Descripcion = descripcion;

            Movimientos = new List<MovimientoStock>();
        }
    }
}
