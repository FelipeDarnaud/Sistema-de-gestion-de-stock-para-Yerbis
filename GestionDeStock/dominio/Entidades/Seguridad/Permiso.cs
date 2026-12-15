using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dominio.Entidades.Seguridad
{
    public class Permiso
    {
        public int IdPermiso { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }

        // Relaciones
        public List<RolPermiso> RolesPermisos { get; set; }

        // Constructor vacío
        public Permiso()
        {
            Nombre = string.Empty;
            RolesPermisos = new List<RolPermiso>();
        }

        // Constructor parametrizado
        public Permiso(int idPermiso, string nombre, string descripcion)
        {
            IdPermiso = idPermiso;
            Nombre = nombre;
            Descripcion = descripcion;

            RolesPermisos = new List<RolPermiso>();
        }
    }
}
