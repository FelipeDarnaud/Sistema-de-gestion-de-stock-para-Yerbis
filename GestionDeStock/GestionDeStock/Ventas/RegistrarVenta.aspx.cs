using dominio.Entidades.Clientes;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI.WebControls;
using dominio.Entidades.Ventas;
using negocio.Servicios.Ventas;
using negocio.Servicios.Productos;
using negocio.Servicios.Clientes;
using negocio.Servicios.Seguridad;
using negocio.Servicios.Stock;

namespace GestionDeStock.Ventas
{
    public partial class RegistrarVenta : System.Web.UI.Page
    {

        private System.Data.DataTable Carrito
        {
            get
            {
                var tabla = ViewState["Carrito"] as System.Data.DataTable;
                if (tabla == null)
                {
                    tabla = new System.Data.DataTable(); tabla.Columns.Add("Id", typeof(int)); tabla.Columns.Add("Codigo"); tabla.Columns.Add("Nombre");
                    tabla.Columns.Add("Cantidad", typeof(decimal)); tabla.Columns.Add("Precio", typeof(decimal)); tabla.Columns.Add("Subtotal", typeof(decimal));
                    ViewState["Carrito"] = tabla;
                }
                return tabla;
            }
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            btnNuevoCliente.Visible = SeguridadWeb.PuedeAgregarClientes;
            if (!SeguridadWeb.PuedeAgregarClientes) pnlNuevoCliente.Visible = false;
            if (!IsPostBack) Ejecutar(() => {
                NuevaOperacion(); CargarProductos();
                Opciones(ddlPago, new FormaPagoService().Listar().Where(p => p.Activo).ToList(), "IdFormaPago", "Nombre", "Seleccionar forma de pago");
                MostrarCarrito();
            });
        }
        private void NuevaOperacion() { string token = Guid.NewGuid().ToString("N"); ViewState["Token"] = token; Session["Venta:" + token] = 0; }
        private static decimal Numero(string texto, string campo, int decimales)
        {
            decimal valor;
            if (!decimal.TryParse(texto.Trim().Replace(',', '.'), NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out valor)
                || valor < 0 || valor >= 1000000000000000m || decimal.Round(valor, decimales) != valor)
                throw new ArgumentException(campo + ": ingresá un número no negativo, sin separadores de miles y con hasta " + decimales + " decimales.");
            return valor;
        }
        private decimal Descuento()
        {
            decimal descuento = Numero(txtDescuento.Text, "Descuento", 2);
            if (descuento > 100) throw new ArgumentException("El descuento no puede superar el 100%.");
            return descuento;
        }
        private void CargarProductos()
        {
            var productos = new ProductoService().Listar()
                .Where(p => p.Activo && p.StockActual > 0)
                .OrderBy(p => NumeroCodigoYerbis(p.Codigo))
                .ThenBy(p => p.Codigo, StringComparer.OrdinalIgnoreCase)
                .Select(p => new { p.IdProducto, Nombre = p.Codigo + " · " + p.Nombre + " · " + p.PrecioVentaActual.ToString("C2") + " · Stock: " + p.StockActual.ToString("0.###") }).ToList();
            Opciones(ddlProducto, productos, "IdProducto", "Nombre", "Seleccionar producto");
        }
        private static long NumeroCodigoYerbis(string codigo)
        {
            long numero;
            if (!string.IsNullOrEmpty(codigo) && codigo.StartsWith("Y", StringComparison.OrdinalIgnoreCase) &&
                long.TryParse(codigo.Substring(1), NumberStyles.None, CultureInfo.InvariantCulture, out numero))
                return numero;

            return long.MaxValue;
        }

        private void MostrarCarrito()
        {
            gvCarrito.DataSource = Carrito; gvCarrito.DataBind();
            // El carrito y cada l?nea exponen el mismo subtotal a trav?s del Composite.
            IComponenteVenta carrito = new GrupoDetallesVenta(DetallesCarrito());
            decimal subtotal = carrito.Subtotal;
            decimal descuento = Math.Round(subtotal * Descuento() / 100, 2, MidpointRounding.AwayFromZero);
            litResumen.Text = "Subtotal: " + subtotal.ToString("C2") + " · Descuento: " + descuento.ToString("C2") + " · Total: " + (subtotal - descuento).ToString("C2");
            btnConfirmar.Enabled = Carrito.Rows.Count > 0;
        }
        private IEnumerable<DetalleVenta> DetallesCarrito()
        {
            return Carrito.Rows.Cast<System.Data.DataRow>().Select(fila => new DetalleVenta
            {
                IdProducto = (int)fila["Id"],
                Cantidad = (decimal)fila["Cantidad"],
                PrecioUnitario = (decimal)fila["Precio"],
                Subtotal = (decimal)fila["Subtotal"]
            });
        }

        protected void Agregar_Click(object sender, EventArgs e)
        {
            Ejecutar(() => {
                Descuento();
                var p = new ProductoService().ObtenerPorId(Id(ddlProducto.SelectedValue));
                if (p == null || !p.Activo) throw new InvalidOperationException("El producto no existe o está inactivo.");
                decimal cantidad = Numero(txtCantidad.Text, "Cantidad", 3);
                if (cantidad <= 0 || cantidad > p.StockActual) throw new ArgumentException("La cantidad debe ser mayor que cero y no superar el stock disponible (" + p.StockActual.ToString("0.###") + ").");
                decimal subtotal = Math.Round(cantidad * p.PrecioVentaActual, 2, MidpointRounding.AwayFromZero);
                if (subtotal >= 10000000000000000m) throw new ArgumentException("El importe supera el máximo permitido.");
                var fila = Carrito.Rows.Cast<System.Data.DataRow>().FirstOrDefault(r => (int)r["Id"] == p.IdProducto);
                if (fila == null) Carrito.Rows.Add(p.IdProducto, p.Codigo, p.Nombre, cantidad, p.PrecioVentaActual, subtotal);
                else { fila["Cantidad"] = cantidad; fila["Precio"] = p.PrecioVentaActual; fila["Subtotal"] = subtotal; }
                MostrarCarrito(); lnkVenta.Visible = false;
            });
        }
        protected void Carrito_Command(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "QuitarProducto") return;
            Ejecutar(() => { int id = Id(e.CommandArgument.ToString()); var fila = Carrito.Rows.Cast<System.Data.DataRow>().FirstOrDefault(r => (int)r["Id"] == id); if (fila != null) Carrito.Rows.Remove(fila); MostrarCarrito(); });
        }
        protected void Calcular_Click(object sender, EventArgs e) { Ejecutar(MostrarCarrito); }
        protected void Vaciar_Click(object sender, EventArgs e) { Ejecutar(() => { Carrito.Clear(); txtDescuento.Text = "0"; MostrarCarrito(); }); }
        protected void Actualizar_Click(object sender, EventArgs e)
        {
            Ejecutar(() => {
                var productos = new ProductoService().Listar().ToDictionary(p => p.IdProducto);
                foreach (System.Data.DataRow fila in Carrito.Rows)
                {
                    int id = (int)fila["Id"];
                    if (!productos.ContainsKey(id) || !productos[id].Activo) throw new InvalidOperationException("Un producto del carrito está inactivo. Quitalo antes de continuar.");
                }
                foreach (System.Data.DataRow fila in Carrito.Rows)
                {
                    var p = productos[(int)fila["Id"]]; fila["Precio"] = p.PrecioVentaActual;
                    fila["Subtotal"] = Math.Round((decimal)fila["Cantidad"] * p.PrecioVentaActual, 2, MidpointRounding.AwayFromZero);
                }
                MostrarCarrito(); CargarProductos(); Avisar("Precios actualizados. Revisá el total antes de confirmar.", true);
            });
        }
        protected void Confirmar_Click(object sender, EventArgs e)
        {
            Ejecutar(() => {
                if (!SeguridadWeb.PuedeRegistrarVentas)
                    throw new InvalidOperationException("Tu grupo no tiene permiso para registrar ventas.");
                string token = ViewState["Token"] as string;
                if (token == null || Session["Venta:" + token] == null) throw new InvalidOperationException("La sesión de esta venta venció. Recargá la página antes de continuar.");
                int anterior = (int)Session["Venta:" + token];
                if (anterior > 0) { Carrito.Clear(); txtDescuento.Text = "0"; MostrarCarrito(); LimpiarCliente(); MostrarVenta(anterior); Avisar("Esta venta ya fue registrada. No se volvió a descontar stock.", true); return; }
                var venta = new Venta(IdClienteSeleccionado(), SeguridadWeb.UsuarioActual.IdUsuario);
                var detalles = DetallesCarrito().ToList();
                int id = new VentaService().RegistrarConfirmada(venta, detalles, Id(ddlPago.SelectedValue), Descuento(), txtObservaciones.Text);
                Session["Venta:" + token] = id;
                Carrito.Clear(); txtDescuento.Text = "0"; txtObservaciones.Text = ""; LimpiarCliente(); NuevaOperacion(); MostrarCarrito(); MostrarVenta(id); CargarProductos();
                Avisar("Venta #" + id + " confirmada. El pago y el movimiento quedaron registrados y el stock se actualizó.", true);
            });
        }
        private int IdClienteSeleccionado()
        {
            if (!(ViewState["ClienteSeleccionado"] is int id))
                throw new ArgumentException("Buscá y seleccioná un cliente para la venta.");
            return id;
        }

        protected void BuscarCliente_Click(object sender, EventArgs e)
        {
            Ejecutar(() =>
            {
                string texto = txtBuscarCliente.Text.Trim();
                gvClientes.DataSource = null;
                gvClientes.DataBind();
                if (texto.Length < 2)
                {
                    litResultadosClientes.Text = "Ingresá al menos dos caracteres.";
                    return;
                }

                var comparador = CultureInfo.CurrentCulture.CompareInfo;
                var opciones = CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace;
                var resultados = new ClienteService().Listar().Where(c => c.Activo)
                    .Select(c => new { c.IdCliente, Nombre = NombreCliente(c), c.Documento })
                    .Where(c => comparador.IndexOf(c.Nombre, texto, opciones) >= 0
                        || comparador.IndexOf(c.Documento ?? "", texto, opciones) >= 0)
                    .OrderBy(c => c.Nombre).ThenBy(c => c.IdCliente).Take(11).ToList();
                gvClientes.DataSource = resultados.Take(10).ToList();
                gvClientes.DataBind();
                litResultadosClientes.Text = resultados.Count == 0 ? "No se encontraron clientes activos."
                    : resultados.Count > 10 ? "Se muestran 10 coincidencias. Escribí más caracteres para precisar."
                    : "";
            });
        }

        protected void Clientes_Command(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "SeleccionarCliente")
                return;

            Ejecutar(() =>
            {
                var cliente = new ClienteService().ObtenerPorId(Id(e.CommandArgument.ToString()));
                if (cliente == null || !cliente.Activo)
                    throw new InvalidOperationException("El cliente ya no está disponible.");
                SeleccionarCliente(cliente, cliente.IdCliente);
            });
        }

        protected void NuevoCliente_Click(object sender, EventArgs e)
        {
            if (!SeguridadWeb.PuedeAgregarClientes) return;
            string token = Guid.NewGuid().ToString("N");
            ViewState["AltaCliente"] = token;
            Session["AltaCliente:" + token] = 0;
            txtClienteNombre.Text = txtClienteApellido.Text = txtClienteDocumento.Text = "";
            txtClienteTelefono.Text = txtClienteEmail.Text = "";
            pnlNuevoCliente.Visible = true;
        }

        protected void GuardarCliente_Click(object sender, EventArgs e)
        {
            Ejecutar(() =>
            {
                if (!SeguridadWeb.PuedeAgregarClientes)
                    throw new InvalidOperationException("Tu grupo no tiene permiso para agregar clientes.");
                string token = ViewState["AltaCliente"] as string;
                if (token == null || !(Session["AltaCliente:" + token] is int idPrevio))
                    throw new InvalidOperationException("Volvé a abrir el formulario de nuevo cliente.");

                var servicio = new ClienteService();
                if (idPrevio > 0)
                {
                    var existente = servicio.ObtenerPorId(idPrevio);
                    if (existente == null || !existente.Activo)
                        throw new InvalidOperationException("El cliente ya no está disponible.");
                    SeleccionarCliente(existente, idPrevio);
                    return;
                }

                var cliente = new Cliente
                {
                    Nombre = txtClienteNombre.Text,
                    Apellido = txtClienteApellido.Text,
                    Documento = txtClienteDocumento.Text,
                    Telefono = txtClienteTelefono.Text,
                    Email = txtClienteEmail.Text
                };
                int id;
                try
                {
                    id = servicio.Agregar(cliente);
                }
                catch (System.Data.SqlClient.SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
                {
                    throw new InvalidOperationException("Ya existe un cliente con ese documento. Buscalo para seleccionarlo.");
                }

                Session["AltaCliente:" + token] = id;
                SeleccionarCliente(cliente, id);
                Avisar("Cliente guardado y seleccionado.", true);
            });
        }

        protected void CancelarCliente_Click(object sender, EventArgs e)
        {
            if (ViewState["AltaCliente"] is string token)
                Session.Remove("AltaCliente:" + token);
            ViewState.Remove("AltaCliente");
            pnlNuevoCliente.Visible = false;
        }

        private static string NombreCliente(Cliente cliente)
        {
            return (cliente.Nombre + " " + cliente.Apellido).Trim();
        }

        private void SeleccionarCliente(Cliente cliente, int id)
        {
            ViewState["ClienteSeleccionado"] = id;
            litClienteSeleccionado.Text = "Cliente seleccionado: " + NombreCliente(cliente)
                + (string.IsNullOrWhiteSpace(cliente.Documento) ? "" : " · Documento: " + cliente.Documento);
            pnlNuevoCliente.Visible = false;
            LimpiarBusquedaCliente();
        }

        private void LimpiarCliente()
        {
            ViewState.Remove("ClienteSeleccionado");
            litClienteSeleccionado.Text = "Seleccioná un cliente para la venta.";
            pnlNuevoCliente.Visible = false;
            LimpiarBusquedaCliente();
        }

        private void LimpiarBusquedaCliente()
        {
            txtBuscarCliente.Text = "";
            litResultadosClientes.Text = "";
            gvClientes.DataSource = null;
            gvClientes.DataBind();
        }

        private void MostrarVenta(int id) { lnkVenta.NavigateUrl = "HistorialVentas.aspx?id=" + id; lnkVenta.Visible = true; }

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);
            if (Session["ClaveFormularios"] == null) Session["ClaveFormularios"] = Guid.NewGuid().ToString("N");
            ViewStateUserKey = (string)Session["ClaveFormularios"];
        }
        private void Ejecutar(Action accion)
        {
            pnlMensaje.Visible = false;
            try { accion(); }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Error en ventas: {0}", ex);
                var sql = ex as System.Data.SqlClient.SqlException;
                string mensaje = ex is ArgumentException || ex is InvalidOperationException ? ex.Message
                    : sql != null && sql.Number >= 50101 && sql.Number <= 50120 ? sql.Message
                    : "No se pudo completar la operación. Revisá la conexión y volvé a intentarlo.";
                Avisar(mensaje, false);
            }
        }
        private void Avisar(string mensaje, bool correcto)
        {
            litMensaje.Text = mensaje;
            pnlMensaje.CssClass = correcto ? "alert alert-success" : "alert alert-warning";
            pnlMensaje.Visible = true;
        }
        private static int Id(string valor)
        {
            int id;
            if (!int.TryParse(valor, out id) || id <= 0) throw new ArgumentException("Seleccioná una opción válida.");
            return id;
        }
        private void Opciones(DropDownList lista, object datos, string valor, string texto, string primera)
        {
            lista.DataSource = datos; lista.DataValueField = valor; lista.DataTextField = texto; lista.DataBind();
            lista.Items.Insert(0, new ListItem(primera, ""));
        }
    }
}
