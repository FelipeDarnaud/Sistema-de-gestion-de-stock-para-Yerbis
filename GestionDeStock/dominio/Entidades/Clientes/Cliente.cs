using dominio.Entidades.Ventas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dominio.Entidades.Clientes
{
    public class Cliente
    {
        public int IdCliente { get; set; }

        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Documento { get; set; }
        public string Telefono { get; set; }
        public string Email { get; set; }
        public string Direccion { get; set; }

        public bool Activo { get; set; }
        public DateTime FechaCreacion { get; set; }

        // Relaciones
        public List<Venta> Ventas { get; set; }

        public Cliente()
        {
            Nombre = string.Empty;
            Apellido = null;
            Documento = null;
            Telefono = null;
            Email = null;
            Direccion = null;

            Activo = true;
            FechaCreacion = DateTime.Now;

            Ventas = new List<Venta>();
        }

        // Constructor completo
        public Cliente(
            int idCliente,
            string nombre,
            string apellido,
            string documento,
            string telefono,
            string email,
            string direccion,
            bool activo,
            DateTime fechaCreacion)
        {
            IdCliente = idCliente;
            Nombre = nombre;
            Apellido = apellido;
            Documento = documento;
            Telefono = telefono;
            Email = email;
            Direccion = direccion;
            Activo = activo;
            FechaCreacion = fechaCreacion;

            Ventas = new List<Venta>();
        }

        // Constructor para registrar un cliente nuevo
        public Cliente(
            string nombre,
            string apellido,
            string documento,
            string telefono,
            string email,
            string direccion)
        {
            Nombre = nombre;
            Apellido = apellido;
            Documento = documento;
            Telefono = telefono;
            Email = email;
            Direccion = direccion;

            Activo = true;
            FechaCreacion = DateTime.Now;

            Ventas = new List<Venta>();
        }
    }
}
