using dominio.Entidades.Proveedores;
using negocio.Repositorios.Proveedores;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace negocio.Servicios.Proveedores
{
    public class ProveedorService
    {
        private readonly ProveedorRepository repository;

        public ProveedorService()
        {
            repository = new ProveedorRepository();
        }

        public List<Proveedor> Listar()
        {
            return repository.Listar();
        }

        public Proveedor ObtenerPorId(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El ID del proveedor debe ser válido.");

            return repository.ObtenerPorId(id);
        }

        public int Agregar(Proveedor proveedor)
        {
            ValidarProveedor(proveedor);
            NormalizarDatos(proveedor);

            return repository.Agregar(proveedor);
        }

        public void Modificar(Proveedor proveedor)
        {
            if (proveedor == null)
                throw new ArgumentNullException("proveedor");

            if (proveedor.IdProveedor <= 0)
                throw new ArgumentException("El ID del proveedor debe ser válido.");

            ValidarProveedor(proveedor);
            NormalizarDatos(proveedor);

            repository.Modificar(proveedor);
        }

        public void Activar(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El ID del proveedor debe ser válido.");
            if (!repository.Activar(id))
                throw new InvalidOperationException("El proveedor ya no existe.");
        }

        public void Desactivar(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El ID del proveedor debe ser válido.");

            repository.Desactivar(id);
        }

        private void ValidarProveedor(Proveedor proveedor)
        {
            if (proveedor == null)
                throw new ArgumentNullException("proveedor");

            if (string.IsNullOrWhiteSpace(proveedor.Nombre))
                throw new ArgumentException("El nombre del proveedor es obligatorio.");

            if (proveedor.Nombre.Trim().Length > 150)
                throw new ArgumentException("El nombre no puede superar los 150 caracteres.");

            if (!string.IsNullOrWhiteSpace(proveedor.CUIT) &&
                proveedor.CUIT.Trim().Length > 20)
                throw new ArgumentException("El CUIT no puede superar los 20 caracteres.");

            if (!string.IsNullOrWhiteSpace(proveedor.Telefono) &&
                proveedor.Telefono.Trim().Length > 40)
                throw new ArgumentException("El teléfono no puede superar los 40 caracteres.");

            if (!string.IsNullOrWhiteSpace(proveedor.Email))
            {
                if (proveedor.Email.Trim().Length > 254)
                    throw new ArgumentException("El email no puede superar los 254 caracteres.");

                if (!proveedor.Email.Contains("@"))
                    throw new ArgumentException("El email ingresado no es válido.");
            }

            if (!string.IsNullOrWhiteSpace(proveedor.Direccion) &&
                proveedor.Direccion.Trim().Length > 250)
                throw new ArgumentException("La dirección no puede superar los 250 caracteres.");
        }

        private void NormalizarDatos(Proveedor proveedor)
        {
            proveedor.Nombre = proveedor.Nombre.Trim();

            proveedor.CUIT = LimpiarTextoOpcional(proveedor.CUIT);
            proveedor.Telefono = LimpiarTextoOpcional(proveedor.Telefono);
            proveedor.Email = LimpiarTextoOpcional(proveedor.Email);
            proveedor.Direccion = LimpiarTextoOpcional(proveedor.Direccion);
        }

        private string LimpiarTextoOpcional(string valor)
        {
            if (string.IsNullOrWhiteSpace(valor))
                return null;

            return valor.Trim();
        }
    }
}
