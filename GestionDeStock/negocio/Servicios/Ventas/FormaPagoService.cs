using dominio.Entidades.Ventas;
using negocio.Repositorios.Ventas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace negocio.Servicios.Ventas
{
    public class FormaPagoService
    {
        private readonly FormaPagoRepository repositorio;

        public FormaPagoService()
        {
            repositorio = new FormaPagoRepository();
        }

        public List<FormaPago> Listar()
        {
            return repositorio.Listar();
        }

        public FormaPago ObtenerPorId(int id)
        {
            if (id <= 0)
                throw new ArgumentException(
                    "El identificador debe ser mayor a cero."
                );

            return repositorio.ObtenerPorId(id);
        }

        public int Agregar(FormaPago formaPago)
        {
            ValidarFormaPago(formaPago);

            return repositorio.Agregar(formaPago);
        }

        public void Modificar(FormaPago formaPago)
        {
            ValidarFormaPago(formaPago);

            if (formaPago.IdFormaPago <= 0)
                throw new ArgumentException(
                    "El identificador de la forma de pago no es válido."
                );

            FormaPago existente =
                repositorio.ObtenerPorId(formaPago.IdFormaPago);

            if (existente == null)
                throw new Exception(
                    "La forma de pago que intenta modificar no existe."
                );

            if (!existente.Activo)
                throw new Exception(
                    "No se puede modificar una forma de pago inactiva."
                );

            repositorio.Modificar(formaPago);
        }

        public void Desactivar(int id)
        {
            if (id <= 0)
                throw new ArgumentException(
                    "El identificador debe ser mayor a cero."
                );

            FormaPago existente = repositorio.ObtenerPorId(id);

            if (existente == null)
                throw new Exception(
                    "La forma de pago que intenta desactivar no existe."
                );

            if (!existente.Activo)
                throw new Exception(
                    "La forma de pago ya se encuentra inactiva."
                );

            repositorio.Desactivar(id);
        }

        private void ValidarFormaPago(FormaPago formaPago)
        {
            if (formaPago == null)
                throw new ArgumentNullException(
                    "formaPago",
                    "La forma de pago no puede ser nula."
                );

            if (string.IsNullOrWhiteSpace(formaPago.Nombre))
                throw new ArgumentException(
                    "El nombre de la forma de pago es obligatorio."
                );

            formaPago.Nombre = formaPago.Nombre.Trim();

            if (formaPago.Nombre.Length > 80)
                throw new ArgumentException(
                    "El nombre no puede superar los 80 caracteres."
                );
        }
    }
}
