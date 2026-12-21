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

namespace GestionDeStock.Ventas
{
    public partial class RegistrarVenta : System.Web.UI.Page
    {

        private int? PedidoEnEdicion
        {
            get { return ViewState["PedidoEnEdicion"] as int?; }
            set { ViewState["PedidoEnEdicion"] = value; }
        }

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
            chkPagado.Visible = SeguridadWeb.PuedeCobrarPedidos;
            btnNuevoCliente.Visible = SeguridadWeb.PuedeAgregarClientes;
            if (!SeguridadWeb.PuedeAgregarClientes) pnlNuevoCliente.Visible = false;
            if (!IsPostBack) Ejecutar(() => {
                NuevaOperacion();
                txtFecha.Text = DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                ddlLocalidad.Items.Add(new ListItem("Seleccioná una localidad", ""));
                foreach (string localidad in PedidoVentaService.Localidades) ddlLocalidad.Items.Add(localidad);
                ddlLocalidad.SelectedValue = "Rosario";
                Opciones(ddlPago, new FormaPagoService().Listar().Where(p => p.Activo &&
                    (p.Nombre == "Efectivo" || p.Nombre == "Transferencia")).ToList(), "IdFormaPago", "Nombre", "Seleccioná una forma de pago");
                if (!string.IsNullOrEmpty(Request.QueryString["editar"])) PrecargarPedido(Id(Request.QueryString["editar"]));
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
        protected void Page_PreRender(object sender, EventArgs e)
        {
            if (!pnlOperacion.Visible) return;
            EjecutarCargaProductos();
        }

        private void EjecutarCargaProductos()
        {
            productosBusqueda.DataSource = new ProductoService().Listar().Where(p => p.Activo)
                .OrderBy(p => NumeroCodigoYerbis(p.Codigo)).ThenBy(p => p.Codigo, StringComparer.OrdinalIgnoreCase);
            productosBusqueda.DataBind();
        }

        private void PrecargarPedido(int id)
        {
            var pedido = new PedidoVentaService().Listar(id).SingleOrDefault();
            if (pedido == null || pedido.Etapa != EtapaPedido.Preparacion)
                throw new InvalidOperationException("Solo se pueden editar los pedidos en preparación.");
            var cliente = new ClienteService().ObtenerPorId(pedido.IdCliente);
            if (cliente == null) throw new InvalidOperationException("El cliente del pedido no está disponible.");
            PedidoEnEdicion = id;
            ViewState["RevisionPedido"] = pedido.Revision;
            tituloVenta.Text = "Editar pedido #" + id;
            btnConfirmar.Text = "Guardar cambios";
            SeleccionarCliente(cliente, pedido.IdCliente);
            txtFecha.Text = pedido.Fecha.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            ddlEntrega.SelectedValue = pedido.Envio ? "envio" : "retiro";
            pnlEnvio.Visible = pedido.Envio;
            ddlLocalidad.SelectedValue = pedido.Envio ? pedido.Localidad : "Rosario";
            txtDireccion.Text = pedido.Direccion;
            txtHorario.Text = pedido.Horario;
            txtTelefonoPedido.Text = pedido.Telefono;
            txtObservaciones.Text = pedido.Observaciones;
            txtDescuento.Text = pedido.PorcentajeDescuento.ToString("0.##", CultureInfo.CurrentCulture);
            chkPagado.Checked = false;
            chkPagado.Text = " Registrar cobro del saldo";
            ViewState["CobradoPedido"] = pedido.Cobrado;
            if (ddlPago.Items.FindByValue(pedido.IdFormaPago.ToString()) != null)
                ddlPago.SelectedValue = pedido.IdFormaPago.ToString();

            var productos = new ProductoService().Listar().ToDictionary(p => p.IdProducto);
            foreach (var detalle in new DetalleVentaService().ListarPorVenta(id))
            {
                var producto = productos[detalle.IdProducto];
                Carrito.Rows.Add(detalle.IdProducto, producto.Codigo, producto.Nombre, detalle.Cantidad,
                    detalle.PrecioUnitario, detalle.Subtotal);
            }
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
            var stock = new ProductoService().Listar().ToDictionary(p => p.IdProducto, p => p.StockActual);
            gvCarrito.DataSource = Carrito.Rows.Cast<System.Data.DataRow>().Select(fila => new {
                Id = (int)fila["Id"], Codigo = fila["Codigo"], Nombre = fila["Nombre"],
                Cantidad = (decimal)fila["Cantidad"], Precio = fila["Precio"], Subtotal = fila["Subtotal"],
                StockActual = stock.TryGetValue((int)fila["Id"], out decimal disponible) ? disponible : 0
            }).ToList();
            gvCarrito.DataBind();
            // El carrito y cada l?nea exponen el mismo subtotal a trav?s del Composite.
            IComponenteVenta carrito = new GrupoDetallesVenta(DetallesCarrito());
            decimal subtotal = carrito.Subtotal;
            decimal descuento = Math.Round(subtotal * Descuento() / 100, 2, MidpointRounding.AwayFromZero);
            litResumen.Text = "Subtotal: " + subtotal.ToString("C2") + " · Descuento: " + descuento.ToString("C2") + " · Total: " + (subtotal - descuento).ToString("C2");
            btnConfirmar.Enabled = Carrito.Rows.Count > 0;
            pnlCobroPrevio.Visible = PedidoEnEdicion.HasValue;
            if (pnlCobroPrevio.Visible)
            {
                decimal cobrado = (decimal?)ViewState["CobradoPedido"] ?? 0m;
                pnlOperacion.Attributes["data-cobrado"] = cobrado.ToString(CultureInfo.InvariantCulture);
                decimal diferencia = subtotal - descuento - cobrado;
                litCobroPrevio.Text = "Cobrado: " + cobrado.ToString("C2") +
                    (diferencia >= 0 ? " · Saldo pendiente: " + diferencia.ToString("C2")
                        : " · Importe cobrado de más: " + (-diferencia).ToString("C2"));
            }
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

        private void AplicarCantidades(int? omitir = null)
        {
            var cambios = new Dictionary<int, decimal>();
            foreach (GridViewRow fila in gvCarrito.Rows)
            {
                int id = (int)gvCarrito.DataKeys[fila.RowIndex].Value;
                if (id == omitir) continue;
                decimal cantidad = Numero(((TextBox)fila.FindControl("txtCantidadFila")).Text, "Cantidad", 3);
                if (cantidad <= 0) throw new ArgumentException("La cantidad debe ser mayor que cero.");
                cambios.Add(id, cantidad);
            }
            var filas = Carrito.Rows.Cast<System.Data.DataRow>().Where(fila => cambios.ContainsKey((int)fila["Id"])).ToList();
            foreach (var fila in filas)
                CalcularSubtotal(cambios[(int)fila["Id"]], (decimal)fila["Precio"]);
            foreach (var fila in filas)
            {
                decimal cantidad = cambios[(int)fila["Id"]];
                fila["Cantidad"] = cantidad;
                fila["Subtotal"] = CalcularSubtotal(cantidad, (decimal)fila["Precio"]);
            }
        }

        private static decimal CalcularSubtotal(decimal cantidad, decimal precio)
        {
            decimal subtotal = Math.Round(cantidad * precio, 2, MidpointRounding.AwayFromZero);
            if (subtotal >= 10000000000000000m) throw new ArgumentException("El importe supera el máximo permitido.");
            return subtotal;
        }

        protected void Agregar_Click(object sender, EventArgs e)
        {
            Ejecutar(() =>
            {
                IdClienteSeleccionado();
                AplicarCantidades();
                var producto = new ProductoService().ObtenerPorId(Id(productoElegido.Value));
                if (producto == null || !producto.Activo)
                    throw new InvalidOperationException("El producto ya no está disponible.");
                var fila = Carrito.Rows.Cast<System.Data.DataRow>().SingleOrDefault(r => (int)r["Id"] == producto.IdProducto);
                if (fila == null)
                    Carrito.Rows.Add(producto.IdProducto, producto.Codigo, producto.Nombre, 1m, producto.PrecioVentaActual, producto.PrecioVentaActual);
                else
                {
                    decimal cantidad = (decimal)fila["Cantidad"] + 1;
                    fila["Subtotal"] = CalcularSubtotal(cantidad, (decimal)fila["Precio"]);
                    fila["Cantidad"] = cantidad;
                }
                txtBuscarProducto.Text = productoElegido.Value = "";
                MostrarCarrito();
                txtBuscarProducto.Focus();
            });
        }

        protected void Carrito_Command(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "QuitarProducto") return;
            Ejecutar(() =>
            {
                int id = Id(e.CommandArgument.ToString());
                AplicarCantidades(id);
                var fila = Carrito.Rows.Cast<System.Data.DataRow>().SingleOrDefault(r => (int)r["Id"] == id);
                if (fila != null) Carrito.Rows.Remove(fila);
                MostrarCarrito();
            });
        }

        protected void Vaciar_Click(object sender, EventArgs e) { Ejecutar(() => { Carrito.Clear(); txtDescuento.Text = "0"; MostrarCarrito(); }); }
        protected void Actualizar_Click(object sender, EventArgs e)
        {
            Ejecutar(() => {
                AplicarCantidades();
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
                MostrarCarrito(); Avisar("Precios actualizados. Revisá el total antes de confirmar.", true);
            });
        }
        protected void Confirmar_Click(object sender, EventArgs e)
        {
            Ejecutar(() => {
                if (PedidoEnEdicion.HasValue ? !SeguridadWeb.PuedeEditarPedidosVentas : !SeguridadWeb.PuedeRegistrarVentas)
                    throw new InvalidOperationException("Tu grupo no tiene permiso para guardar este pedido.");
                if (chkPagado.Checked && !SeguridadWeb.PuedeCobrarPedidos)
                    throw new InvalidOperationException("Tu grupo no tiene permiso para registrar el cobro.");
                string token = ViewState["Token"] as string;
                if (token == null || Session["Venta:" + token] == null) throw new InvalidOperationException("La sesión de esta venta venció. Recargá la página antes de continuar.");
                int anterior = (int)Session["Venta:" + token];
                if (anterior > 0) { Carrito.Clear(); txtDescuento.Text = "0"; MostrarCarrito(); LimpiarCliente(); MostrarVenta(anterior); Avisar("Este pedido ya fue guardado.", true); return; }
                if (!DateTime.TryParseExact(txtFecha.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out DateTime fecha))
                    throw new ArgumentException("Ingresá una fecha de venta válida.");
                AplicarCantidades();
                var pedido = new PedidoVenta {
                    Revision = (int?)ViewState["RevisionPedido"] ?? 0,
                    Fecha = fecha, Envio = ddlEntrega.SelectedValue == "envio", Pagado = chkPagado.Checked,
                    Localidad = ddlLocalidad.SelectedValue, Direccion = txtDireccion.Text.Trim(),
                    Horario = txtHorario.Text.Trim(), Telefono = txtTelefonoPedido.Text.Trim(),
                    Observaciones = txtObservaciones.Text.Trim()
                };
                int id = new PedidoVentaService().Guardar(Guid.ParseExact(token, "N"), IdClienteSeleccionado(),
                    SeguridadWeb.UsuarioActual.IdUsuario, Id(ddlPago.SelectedValue), Descuento(), pedido, DetallesCarrito(), PedidoEnEdicion);
                Session["Venta:" + token] = id;
                if (PedidoEnEdicion.HasValue)
                {
                    Response.Redirect("Pedidos.aspx?id=" + id + "&editado=1", false);
                    Context.ApplicationInstance.CompleteRequest();
                    return;
                }
                Carrito.Clear();
                txtDescuento.Text = "0";
                txtObservaciones.Text = txtDireccion.Text = txtHorario.Text = txtBuscarProducto.Text = "";
                txtFecha.Text = DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                ddlEntrega.SelectedIndex = ddlLocalidad.SelectedIndex = ddlPago.SelectedIndex = 0;
                ddlLocalidad.SelectedValue = "Rosario";
                pnlEnvio.Visible = true;
                chkPagado.Checked = false;
                LimpiarCliente();
                NuevaOperacion();
                MostrarCarrito();
                MostrarVenta(id);
                Avisar("Pedido #" + id + " guardado en En preparación.", true);
            });
        }
        private int IdClienteSeleccionado()
        {
            if (!(ViewState["ClienteSeleccionado"] is int id))
                throw new ArgumentException("Buscá y seleccioná un cliente para la venta.");
            return id;
        }

        protected void SeleccionarCliente_Click(object sender, EventArgs e)
        {
            Ejecutar(() =>
            {
                if (PedidoEnEdicion.HasValue ? !SeguridadWeb.PuedeEditarPedidosVentas : !SeguridadWeb.PuedeRegistrarVentas)
                    throw new InvalidOperationException("Tu grupo no puede seleccionar clientes para esta operación.");
                var cliente = new ClienteService().ObtenerPorId(Id(clienteElegido.Value));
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
            var abiertos = new PedidoVentaService().AbiertosSinPagar(id).Where(n => n != PedidoEnEdicion).ToList();
            ViewState["ClienteSeleccionado"] = id;
            litClienteSeleccionado.Text = NombreCliente(cliente);
            txtTelefonoPedido.Text = cliente.Telefono ?? "";
            pnlDeuda.Visible = abiertos.Count > 0;
            litDeuda.Text = abiertos.Count > 0
                ? "Este cliente tiene ventas abiertas sin pagar: " + string.Join(", ", abiertos.Select(n => "#" + n)) + "."
                : "";
            pnlClienteElegido.Visible = pnlOperacion.Visible = true;
            pnlSeleccionCliente.Visible = pnlNuevoCliente.Visible = false;
            lnkVenta.Visible = false;
            LimpiarBusquedaCliente();
        }

        protected void CambiarCliente_Click(object sender, EventArgs e)
        {
            Ejecutar(() =>
            {
                AplicarCantidades();
                MostrarCarrito();
                LimpiarCliente();
                chkPagado.Checked = false;
            });
        }


        protected void Entrega_Changed(object sender, EventArgs e)
        {
            pnlEnvio.Visible = ddlEntrega.SelectedValue == "envio";
        }

        private void LimpiarCliente()
        {
            ViewState.Remove("ClienteSeleccionado");
            litClienteSeleccionado.Text = txtTelefonoPedido.Text = litDeuda.Text = "";
            pnlClienteElegido.Visible = pnlOperacion.Visible = pnlNuevoCliente.Visible = pnlDeuda.Visible = false;
            pnlSeleccionCliente.Visible = true;
            LimpiarBusquedaCliente();
        }

        private void LimpiarBusquedaCliente()
        {
            txtBuscarCliente.Text = "";
            clienteElegido.Value = "";
        }

        private void MostrarVenta(int id) { lnkVenta.NavigateUrl = "Pedidos.aspx?id=" + id; lnkVenta.Visible = SeguridadWeb.PuedeVerPedidosVentas; }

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
