using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dominio.Entidades.Proveedores
{
    public class Proveedor
    {
        public int IdProveedor { get; set; }
        public string Nombre { get; set; }
        public string CUIT { get; set; }
        public string Telefono { get; set; }
        public string Email { get; set; }
        public string Direccion { get; set; }
        public bool Activo { get; set; }

        // Relaciones

        public Proveedor()
        {
            Nombre = string.Empty;
            CUIT = null;
            Telefono = null;
            Email = null;
            Direccion = null;
            Activo = true;

        }

        public Proveedor(int idProveedor, string nombre,
            string cuit, string telefono, string email,
            string direccion, bool activo)
        {
            IdProveedor = idProveedor;
            Nombre = nombre;
            CUIT = cuit;
            Telefono = telefono;
            Email = email;
            Direccion = direccion;
            Activo = activo;

        }

        // Constructor para registrar un proveedor
        public Proveedor(string nombre, string cuit,
            string telefono, string email, string direccion)
        {
            Nombre = nombre;
            CUIT = cuit;
            Telefono = telefono;
            Email = email;
            Direccion = direccion;
            Activo = true;

        }
    }
}
