using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dominio.Entidades.Seguridad
{
    public class RolPermiso
    {
        public int IdRol { get; set; }
        public int IdPermiso { get; set; }

        // Relaciones
        public Rol Rol { get; set; }
        public Permiso Permiso { get; set; }

        // Constructor vacío
        public RolPermiso()
        {
        }

        // Constructor parametrizado
        public RolPermiso(int idRol, int idPermiso)
        {
            IdRol = idRol;
            IdPermiso = idPermiso;
        }

        // Constructor con objetos relacionados
        public RolPermiso(Rol rol, Permiso permiso)
        {
            Rol = rol;
            Permiso = permiso;

            IdRol = rol.IdRol;
            IdPermiso = permiso.IdPermiso;
        }
    }
}
