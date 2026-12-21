using dominio.Entidades.Ingresos;
using negocio.Repositorios.Ingresos;
using negocio.Repositorios.Proveedores;
using negocio.Repositorios.Seguridad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace negocio.Servicios.Ingresos
{
    public class IngresoMercaderiaService
    {
        private readonly IngresoMercaderiaRepository repository;
        private readonly ProveedorRepository proveedorRepository;
        private readonly UsuarioRepository usuarioRepository;

        public IngresoMercaderiaService()
        {
            repository = new IngresoMercaderiaRepository();
            proveedorRepository = new ProveedorRepository();
            usuarioRepository = new UsuarioRepository();
        }

        public List<IngresoMercaderia> Listar()
        {
            return repository.Listar();
        }

        public IngresoMercaderia ObtenerPorId(int id)
        {
            if (id <= 0)
                throw new ArgumentException(
                    "El identificador debe ser mayor a cero.");

            return repository.ObtenerPorId(id);
        }

        public int Agregar(IngresoMercaderia ingreso)
        {
            Validar(ingreso);
            ValidarRelaciones(ingreso);

            NormalizarDatos(ingreso);

            return repository.Agregar(ingreso);
        }

        public void Modificar(IngresoMercaderia ingreso)
        {
            Validar(ingreso);

            if (ingreso.IdIngreso <= 0)
                throw new ArgumentException(
                    "El identificador del ingreso no es válido.");

            IngresoMercaderia existente =
                repository.ObtenerPorId(ingreso.IdIngreso);

            if (existente == null)
                throw new InvalidOperationException(
                    "El ingreso seleccionado no existe.");

            if (existente.Estado != "Pendiente")
                throw new InvalidOperationException(
                    "Solo se pueden modificar ingresos pendientes.");

            ValidarRelaciones(ingreso);
            NormalizarDatos(ingreso);

            repository.Modificar(ingreso);
        }

        private void ValidarRelaciones(IngresoMercaderia ingreso)
        {
            var proveedor =
                proveedorRepository.ObtenerPorId(ingreso.IdProveedor);

            if (proveedor == null || !proveedor.Activo)
                throw new InvalidOperationException(
                    "El proveedor no existe o está inactivo.");

            var usuario =
                usuarioRepository.ObtenerPorId(ingreso.IdUsuario);

            if (usuario == null || !usuario.Activo)
                throw new InvalidOperationException(
                    "El usuario responsable no existe o está inactivo.");
        }

        private void Validar(IngresoMercaderia ingreso)
        {
            if (ingreso == null)
                throw new ArgumentNullException("ingreso");

            if (ingreso.IdProveedor <= 0)
                throw new ArgumentException(
                    "Debe seleccionar un proveedor válido.");

            if (ingreso.IdUsuario <= 0)
                throw new ArgumentException(
                    "Debe indicar un usuario responsable válido.");

            if (ingreso.NumeroComprobante != null &&
                ingreso.NumeroComprobante.Trim().Length > 80)
                throw new ArgumentException(
                    "El número de comprobante no puede superar los 80 caracteres.");

            if (ingreso.Observaciones != null &&
                ingreso.Observaciones.Trim().Length > 500)
                throw new ArgumentException(
                    "Las observaciones no pueden superar los 500 caracteres.");
        }

        private void NormalizarDatos(IngresoMercaderia ingreso)
        {
            if (string.IsNullOrWhiteSpace(ingreso.NumeroComprobante))
                ingreso.NumeroComprobante = null;
            else
                ingreso.NumeroComprobante =
                    ingreso.NumeroComprobante.Trim();

            if (string.IsNullOrWhiteSpace(ingreso.Observaciones))
                ingreso.Observaciones = null;
            else
                ingreso.Observaciones = ingreso.Observaciones.Trim();
        }

        public int GuardarPedido(Guid token, IngresoMercaderia ingreso, List<DetalleIngresoMercaderia> detalles)
        {
            Validar(ingreso);
            NormalizarDatos(ingreso);
            ValidarDetallesConfirmacion(detalles);
            return repository.GuardarPedido(token, ingreso, detalles);
        }

        public void CancelarPedido(int idIngreso, int revision)
        {
            repository.CancelarPedido(idIngreso, revision);
        }

        // STATE: confirmación de ingresos de Stock
        public int RegistrarConfirmado(IngresoMercaderia ingreso, List<DetalleIngresoMercaderia> detalles)
        {
            // Una compra nueva empieza pendiente dentro del mismo flujo de confirmación.
            var contexto = new ConfirmacionIngreso(new IngresoPendiente());
            return contexto.Confirmar(() =>
            {
                Validar(ingreso);
                ValidarRelaciones(ingreso);
                NormalizarDatos(ingreso);
                ValidarDetallesConfirmacion(detalles);
                return repository.RegistrarConfirmado(ingreso, detalles);
            });
        }

        public void Confirmar(int idIngreso, int? revision = null)
        {
            var ingreso = ObtenerPorId(idIngreso);
            if (ingreso == null)
                throw new InvalidOperationException("El ingreso no existe.");

            var contexto = new ConfirmacionIngreso(CrearEstado(ingreso.Estado));
            contexto.Confirmar(() =>
            {
                ValidarRelaciones(ingreso);
                var detalles = new DetalleIngresoMercaderiaRepository().ListarPorIngreso(idIngreso);
                ValidarDetallesConfirmacion(detalles);
                repository.Confirmar(idIngreso, revision);
                return idIngreso;
            });
        }

        // Traduce el estado guardado a un objeto que conoce su comportamiento.
        private static IEstadoIngreso CrearEstado(string estado)
        {
            switch (estado)
            {
                case "Pendiente": return new IngresoPendiente();
                case "Confirmado": return new IngresoConfirmado();
                case "Anulado": return new IngresoAnulado();
                default: throw new InvalidOperationException("El estado del ingreso no es válido.");
            }
        }

        // Contexto: conserva el estado actual y le delega la operación.
        private sealed class ConfirmacionIngreso
        {
            private IEstadoIngreso estado;

            public ConfirmacionIngreso(IEstadoIngreso estado)
            {
                this.estado = estado;
            }

            public int Confirmar(Func<int> persistir)
            {
                return estado.Confirmar(this, persistir);
            }

            public void CambiarEstado(IEstadoIngreso siguiente)
            {
                estado = siguiente;
            }
        }

        // State: todos los estados reciben la misma operación.
        private interface IEstadoIngreso
        {
            int Confirmar(ConfirmacionIngreso contexto, Func<int> persistir);
        }

        private sealed class IngresoPendiente : IEstadoIngreso
        {
            public int Confirmar(ConfirmacionIngreso contexto, Func<int> persistir)
            {
                // El repositorio confirma dentro de una transacción. Si falla,
                // la excepción impide cambiar el estado del contexto.
                int id = persistir();
                contexto.CambiarEstado(new IngresoConfirmado());
                return id;
            }
        }

        private sealed class IngresoConfirmado : IEstadoIngreso
        {
            public int Confirmar(ConfirmacionIngreso contexto, Func<int> persistir)
            {
                throw new InvalidOperationException("El ingreso ya está confirmado.");
            }
        }

        private sealed class IngresoAnulado : IEstadoIngreso
        {
            public int Confirmar(ConfirmacionIngreso contexto, Func<int> persistir)
            {
                throw new InvalidOperationException("No se puede confirmar un ingreso anulado.");
            }
        }
        // ===== FIN DEL PATRÓN STATE =====

        private void ValidarDetallesConfirmacion(List<DetalleIngresoMercaderia> detalles)
        {
            if (detalles == null || detalles.Count == 0)
                throw new ArgumentException("Agregá al menos un producto al ingreso.");
            if (detalles.GroupBy(d => d == null ? 0 : d.IdProducto).Any(g => g.Count() > 1))
                throw new ArgumentException("No se puede repetir un producto en el mismo ingreso.");
            foreach (var d in detalles)
            {
                if (d == null || d.IdProducto <= 0 || d.Cantidad <= 0 || d.Cantidad >= 1000000000000000m || decimal.Round(d.Cantidad, 3) != d.Cantidad)
                    throw new ArgumentException("Cada producto debe tener una cantidad positiva con hasta tres decimales.");
                if (d.CostoUnitario < 0 || d.CostoUnitario >= 10000000000000000m || decimal.Round(d.CostoUnitario, 2) != d.CostoUnitario)
                    throw new ArgumentException("El costo debe ser no negativo y tener hasta dos decimales.");
            }
        }

    }
}
