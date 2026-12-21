using dominio.Entidades.Clientes;
using negocio.Repositorios.Clientes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace negocio.Servicios.Clientes
{
    public class ClienteService
    {
        private readonly ClienteRepository repository;

        public ClienteService()
        {
            repository = new ClienteRepository();
        }

        public List<Cliente> Listar()
        {
            return repository.Listar();
        }

        public List<Cliente> BuscarActivos(string texto)
        {
            texto = (texto ?? "").Trim();
            return texto.Length >= 2 && texto.Length <= 200 ? repository.BuscarActivos(texto) : new List<Cliente>();
        }

        public Cliente ObtenerPorId(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El ID del cliente debe ser válido.");

            return repository.ObtenerPorId(id);
        }

        public int Agregar(Cliente cliente)
        {
            ValidarCliente(cliente);
            NormalizarDatos(cliente);

            return repository.Agregar(cliente);
        }

        public void Modificar(Cliente cliente)
        {
            if (cliente == null)
                throw new ArgumentNullException("cliente");

            if (cliente.IdCliente <= 0)
                throw new ArgumentException("El ID del cliente debe ser válido.");

            Cliente existente = repository.ObtenerPorId(cliente.IdCliente);

            if (existente == null || !existente.Activo)
                throw new ArgumentException(
                    "El cliente no existe o está inactivo.");

            ValidarCliente(cliente);
            NormalizarDatos(cliente);

            repository.Modificar(cliente);
        }

        public void Desactivar(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El ID del cliente debe ser válido.");

            Cliente existente = repository.ObtenerPorId(id);

            if (existente == null || !existente.Activo)
                throw new ArgumentException(
                    "El cliente no existe o ya está inactivo.");

            repository.Desactivar(id);
        }

        private void ValidarCliente(Cliente cliente)
        {
            if (cliente == null)
                throw new ArgumentNullException("cliente");

            if (string.IsNullOrWhiteSpace(cliente.Nombre))
                throw new ArgumentException("El nombre del cliente es obligatorio.");

            if (cliente.Nombre.Trim().Length > 100)
                throw new ArgumentException(
                    "El nombre no puede superar los 100 caracteres.");

            if (!string.IsNullOrWhiteSpace(cliente.Apellido) &&
                cliente.Apellido.Trim().Length > 100)
                throw new ArgumentException(
                    "El apellido no puede superar los 100 caracteres.");

            if (!string.IsNullOrWhiteSpace(cliente.Documento) &&
                cliente.Documento.Trim().Length > 30)
                throw new ArgumentException(
                    "El documento no puede superar los 30 caracteres.");

            if (!string.IsNullOrWhiteSpace(cliente.Telefono) &&
                cliente.Telefono.Trim().Length > 40)
                throw new ArgumentException(
                    "El teléfono no puede superar los 40 caracteres.");

            if (!string.IsNullOrWhiteSpace(cliente.Email))
            {
                if (cliente.Email.Trim().Length > 254)
                    throw new ArgumentException(
                        "El email no puede superar los 254 caracteres.");

                if (!cliente.Email.Contains("@"))
                    throw new ArgumentException(
                        "El email ingresado no es válido.");
            }

            if (!string.IsNullOrWhiteSpace(cliente.Direccion) &&
                cliente.Direccion.Trim().Length > 250)
                throw new ArgumentException(
                    "La dirección no puede superar los 250 caracteres.");
        }

        private void NormalizarDatos(Cliente cliente)
        {
            cliente.Nombre = cliente.Nombre.Trim();
            cliente.Apellido = LimpiarTextoOpcional(cliente.Apellido);
            cliente.Documento = LimpiarTextoOpcional(cliente.Documento);
            cliente.Telefono = LimpiarTextoOpcional(cliente.Telefono);
            cliente.Email = LimpiarTextoOpcional(cliente.Email);
            cliente.Direccion = LimpiarTextoOpcional(cliente.Direccion);
        }

        private string LimpiarTextoOpcional(string valor)
        {
            if (string.IsNullOrWhiteSpace(valor))
                return null;

            return valor.Trim();
        }
    }
}
