using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dominio.Entidades.Seguridad
{
    public class Rol
    {
        public int IdRol { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public bool Activo { get; set; }

        // Relaciones
        public List<Usuario> Usuarios { get; set; }
        public List<RolPermiso> RolesPermisos { get; set; }

        // Constructor vacío
        public Rol()
        {
            Nombre = string.Empty;
            Activo = true;
            Usuarios = new List<Usuario>();
            RolesPermisos = new List<RolPermiso>();
        }

        // Constructor parametrizado
        public Rol(int idRol, string nombre, string descripcion, bool activo)
        {
            IdRol = idRol;
            Nombre = nombre;
            Descripcion = descripcion;
            Activo = activo;

            Usuarios = new List<Usuario>();
            RolesPermisos = new List<RolPermiso>();
        }

    }
}
