using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dominio.Entidades.Seguridad
{
    public class Usuario
    {
        public int IdUsuario { get; set; }
        public int IdRol { get; set; }

        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Email { get; set; }
        public string NombreUsuario { get; set; }
        public string PasswordHash { get; set; }

        public bool Activo { get; set; }
        public DateTime FechaCreacion { get; set; }

        // Relación
        public Rol Rol { get; set; }

        // Constructor vacío
        public Usuario()
        {
            Nombre = string.Empty;
            Apellido = string.Empty;
            NombreUsuario = string.Empty;
            PasswordHash = string.Empty;

            Activo = true;
            FechaCreacion = DateTime.Now;
        }

        // Constructor parametrizado
        public Usuario(
            int idUsuario,
            int idRol,
            string nombre,
            string apellido,
            string email,
            string nombreUsuario,
            string passwordHash,
            bool activo,
            DateTime fechaCreacion)
        {
            IdUsuario = idUsuario;
            IdRol = idRol;
            Nombre = nombre;
            Apellido = apellido;
            Email = email;
            NombreUsuario = nombreUsuario;
            PasswordHash = passwordHash;
            Activo = activo;
            FechaCreacion = fechaCreacion;
        }

        // Constructor para crear un usuario nuevo
        public Usuario(
            int idRol,
            string nombre,
            string apellido,
            string email,
            string nombreUsuario,
            string passwordHash)
        {
            IdRol = idRol;
            Nombre = nombre;
            Apellido = apellido;
            Email = email;
            NombreUsuario = nombreUsuario;
            PasswordHash = passwordHash;

            Activo = true;
            FechaCreacion = DateTime.Now;
        }
    }
}
