using System;
using System.Linq;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI.WebControls;
using negocio.Servicios.Productos;
using negocio.Servicios.Proveedores;
using negocio.Servicios.Ingresos;
using negocio.Servicios.Stock;
using negocio.Servicios.Seguridad;
using dominio.Entidades.Ingresos;

namespace GestionDeStock.Paginas
{
    public partial class IngresoStock : System.Web.UI.Page
    {

        private System.Data.DataTable Carrito
        {
            get
            {
                var tabla = ViewState["Carrito"] as System.Data.DataTable;
                if (tabla == null)
                {
                    tabla = new System.Data.DataTable();
                    tabla.Columns.Add("Id", typeof(int)); tabla.Columns.Add("Codigo"); tabla.Columns.Add("Nombre");
                    tabla.Columns.Add("Cantidad", typeof(decimal)); tabla.Columns.Add("Costo", typeof(decimal));
                    tabla.Columns.Add("Subtotal", typeof(decimal), "Cantidad * Costo");
                    ViewState["Carrito"] = tabla;
                }
                return tabla;
            }
        }
        private void NuevaOperacion()
        {
            string token = Guid.NewGuid().ToString("N"); ViewState["Token"] = token;
            Session["Ingreso:" + token] = 0;
        }
        private bool EsCompra => ddlOperacion.SelectedValue == "ingreso";
        private int? ProveedorId
        {
            get { return ViewState["ProveedorId"] as int?; }
            set { ViewState["ProveedorId"] = value; }
        }
        private int? PedidoId
        {
            get { return ViewState["PedidoId"] as int?; }
            set { ViewState["PedidoId"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            phOperacion.Visible = SeguridadWeb.PuedeRegistrarIngresos || SeguridadWeb.PuedeSumarInventario ||
                SeguridadWeb.PuedeDescontarInventario || (Request.QueryString["editar"] != null && SeguridadWeb.PuedeEditarPedidosStock);
            if (IsPostBack) return;
            Ejecutar(() =>
            {
                if (!phOperacion.Visible) return;
                if (!string.IsNullOrEmpty(Request.QueryString["editar"])) Precargar(Id(Request.QueryString["editar"]));
                foreach (ListItem opcion in ddlOperacion.Items.Cast<ListItem>().Where(i => i.Value != "" && !OperacionPermitida(i.Value)).ToList())
                    ddlOperacion.Items.Remove(opcion);
                if (!PedidoId.HasValue) litResponsable.Text = SeguridadWeb.UsuarioActual.NombreUsuario;
                NuevaOperacion();
                MostrarOperacion();
                MostrarCarrito();
            });
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            if (!phOperacion.Visible) return;
            if (pnlBuscarProveedor.Visible && EsCompra && !ProveedorId.HasValue)
            {
                proveedoresBusqueda.DataSource = new ProveedorService().Listar().Where(p => p.Activo).OrderBy(p => p.Nombre);
                proveedoresBusqueda.DataBind();
            }
            if (pnlCarrito.Visible)
            {
                productosBusqueda.DataSource = new ProductoService().Listar().Where(p => p.Activo).OrderBy(p => p.Codigo);
                productosBusqueda.DataBind();
            }
        }

        private void Precargar(int id)
        {
            if (!SeguridadWeb.PuedeEditarPedidosStock)
                throw new InvalidOperationException("Tu grupo no tiene permiso para editar compras.");
            var ingreso = new IngresoMercaderiaService().ObtenerPorId(id);
            if (ingreso == null || ingreso.Estado != "Pendiente")
                throw new InvalidOperationException("Solo se pueden editar los pedidos en camino.");
            ddlOperacion.SelectedValue = "ingreso";
            ddlOperacion.Enabled = false;
            ViewState["Modo"] = "ingreso";
            PedidoId = id;
            ViewState["RevisionPedido"] = ingreso.RevisionPedido;
            litTitulo.Text = "Editar pedido de stock #" + id;
            litResponsable.Text = new UsuarioService().ObtenerPorId(ingreso.IdUsuario)?.NombreUsuario ?? "Responsable del pedido";
            txtObservaciones.Text = ingreso.Observaciones;
            var proveedor = new ProveedorService().ObtenerPorId(ingreso.IdProveedor);
            if (proveedor != null && proveedor.Activo)
            {
                ProveedorId = proveedor.IdProveedor;
                litProveedor.Text = proveedor.Nombre;
            }
            var productos = new ProductoService().Listar().ToDictionary(p => p.IdProducto);
            foreach (var detalle in new DetalleIngresoMercaderiaService().ListarPorIngreso(id))
            {
                var producto = productos[detalle.IdProducto];
                Carrito.Rows.Add(producto.IdProducto, producto.Codigo, producto.Nombre, detalle.Cantidad, detalle.CostoUnitario);
            }
        }

        private bool OperacionPermitida(string operacion)
        {
            switch (operacion)
            {
                case "ingreso": return PedidoId.HasValue ? SeguridadWeb.PuedeEditarPedidosStock : SeguridadWeb.PuedeRegistrarIngresos;
                case "sumar": return SeguridadWeb.PuedeSumarInventario;
                case "descontar": return SeguridadWeb.PuedeDescontarInventario;
                default: return false;
            }
        }

        private void ExigirOperacionHabilitada()
        {
            if (!OperacionPermitida(ddlOperacion.SelectedValue))
                throw new InvalidOperationException("Tu grupo no tiene permiso para realizar esta operación.");
        }

        private void MostrarOperacion()
        {
            pnlDatos.Visible = OperacionPermitida(ddlOperacion.SelectedValue);
            phProveedor.Visible = EsCompra;
            pnlProveedorElegido.Visible = pnlDatos.Visible && EsCompra && ProveedorId.HasValue;
            pnlBuscarProveedor.Visible = pnlDatos.Visible && EsCompra && !ProveedorId.HasValue;
            pnlCarrito.Visible = pnlDatos.Visible && (!EsCompra || ProveedorId.HasValue);
            btnConfirmar.Text = PedidoId.HasValue ? "Guardar cambios" : EsCompra ? "Guardar pedido" : "Confirmar ajuste";
            btnConfirmar.OnClientClick = EsCompra ? "" : "return confirm('¿Confirmar el ajuste y actualizar el stock?');";
            litAyudaOperacion.Text = EsCompra ? "El stock se suma cuando confirmás la recepción en Pedidos de stock."
                : "Al confirmar se actualiza el stock y se registra el movimiento.";
        }

        protected void Operacion_Changed(object sender, EventArgs e)
        {
            Ejecutar(() =>
            {
                if (Carrito.Rows.Count > 0)
                {
                    ddlOperacion.SelectedValue = (string)(ViewState["Modo"] ?? "");
                    throw new ArgumentException("Vaciá el carrito antes de cambiar el tipo de operación.");
                }
                if (ddlOperacion.SelectedValue != "") ExigirOperacionHabilitada();
                ViewState["Modo"] = ddlOperacion.SelectedValue;
                ProveedorId = null;
                MostrarOperacion();
                MostrarCarrito();
            });
        }

        protected void Proveedor_Click(object sender, EventArgs e)
        {
            Ejecutar(() =>
            {
                if (!EsCompra || !OperacionPermitida("ingreso"))
                    throw new InvalidOperationException("Elegí primero la operación de compra.");
                var proveedor = new ProveedorService().ObtenerPorId(Id(proveedorElegido.Value));
                if (proveedor == null || !proveedor.Activo)
                    throw new InvalidOperationException("El proveedor ya no está disponible.");
                ProveedorId = proveedor.IdProveedor;
                litProveedor.Text = proveedor.Nombre;
                proveedorElegido.Value = txtBuscarProveedor.Text = "";
                MostrarOperacion();
                MostrarCarrito();
            });
        }

        protected void CambiarProveedor_Click(object sender, EventArgs e)
        {
            Ejecutar(() =>
            {
                ExigirOperacionHabilitada();
                AplicarCarrito();
                ProveedorId = null;
                MostrarOperacion();
            });
        }

        private void MostrarCarrito()
        {
            gvCarrito.Columns[3].Visible = gvCarrito.Columns[4].Visible = EsCompra;
            if (!pnlCarrito.Visible) return;
            pnlCarrito.Attributes["data-carrito"] = EsCompra ? "compra" : ddlOperacion.SelectedValue;
            var stock = new ProductoService().Listar().ToDictionary(p => p.IdProducto, p => p.StockActual);
            var filas = Carrito.Rows.Cast<System.Data.DataRow>().Select(r => new {
                Id = (int)r["Id"], Codigo = r["Codigo"], Nombre = r["Nombre"],
                Cantidad = (decimal)r["Cantidad"], Costo = (decimal)r["Costo"], Subtotal = (decimal)r["Subtotal"],
                StockActual = stock.TryGetValue((int)r["Id"], out decimal disponible) ? disponible : 0m
            }).ToList();
            gvCarrito.DataSource = filas;
            gvCarrito.DataBind();
            litTotal.Text = EsCompra ? "Costo total del pedido: " + filas.Sum(r => r.Subtotal).ToString("C2")
                : "Unidades a " + (ddlOperacion.SelectedValue == "sumar" ? "sumar: " : "descontar: ") + filas.Sum(r => r.Cantidad).ToString("0.###");
            btnConfirmar.Enabled = filas.Count > 0;
        }

        private void AplicarCarrito(int? omitir = null)
        {
            var cambios = new List<Tuple<System.Data.DataRow, decimal, decimal>>();
            foreach (GridViewRow fila in gvCarrito.Rows)
            {
                int id = (int)gvCarrito.DataKeys[fila.RowIndex].Value;
                if (id == omitir) continue;
                decimal cantidad = Numero(((TextBox)fila.FindControl("cantidadFila")).Text, "Cantidad", 3);
                decimal costo = EsCompra ? Numero(((TextBox)fila.FindControl("costoFila")).Text, "Costo unitario", 2) : 0m;
                if (cantidad <= 0) throw new ArgumentException("La cantidad tiene que ser mayor que cero.");
                if (costo > 0 && cantidad >= 10000000000000000m / costo)
                    throw new ArgumentException("El subtotal supera el máximo permitido.");
                var item = Carrito.Rows.Cast<System.Data.DataRow>().Single(r => (int)r["Id"] == id);
                cambios.Add(Tuple.Create(item, cantidad, costo));
            }
            foreach (var cambio in cambios)
            {
                cambio.Item1["Cantidad"] = cambio.Item2;
                cambio.Item1["Costo"] = cambio.Item3;
            }
        }

        protected void Agregar_Click(object sender, EventArgs e)
        {
            Ejecutar(() =>
            {
                ExigirOperacionHabilitada();
                if (EsCompra && !ProveedorId.HasValue) throw new ArgumentException("Seleccioná un proveedor.");
                AplicarCarrito();
                var producto = new ProductoService().ObtenerPorId(Id(productoElegido.Value));
                if (producto == null || !producto.Activo)
                    throw new InvalidOperationException("El producto ya no está disponible.");
                var fila = Carrito.Rows.Cast<System.Data.DataRow>().SingleOrDefault(r => (int)r["Id"] == producto.IdProducto);
                if (fila == null)
                    Carrito.Rows.Add(producto.IdProducto, producto.Codigo, producto.Nombre, 1m, EsCompra ? producto.CostoActual : 0m);
                else
                    fila["Cantidad"] = (decimal)fila["Cantidad"] + 1m;
                productoElegido.Value = txtBuscarProducto.Text = "";
                MostrarCarrito();
                txtBuscarProducto.Focus();
            });
        }

        protected void Carrito_Command(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "QuitarProducto") return;
            Ejecutar(() =>
            {
                ExigirOperacionHabilitada();
                int id = Id(e.CommandArgument.ToString());
                AplicarCarrito(id);
                var fila = Carrito.Rows.Cast<System.Data.DataRow>().SingleOrDefault(r => (int)r["Id"] == id);
                if (fila != null) Carrito.Rows.Remove(fila);
                MostrarCarrito();
            });
        }

        protected void Vaciar_Click(object sender, EventArgs e)
        {
            Ejecutar(() => { ExigirOperacionHabilitada(); Carrito.Clear(); MostrarCarrito(); });
        }

        protected void Confirmar_Click(object sender, EventArgs e)
        {
            Ejecutar(() =>
            {
                ExigirOperacionHabilitada();
                string token = ViewState["Token"] as string;
                if (!Guid.TryParseExact(token, "N", out Guid operacion) || !(Session["Ingreso:" + token] is int previo))
                    throw new InvalidOperationException("La sesión de esta operación venció. Recargá la página antes de continuar.");
                if (previo > 0)
                {
                    if (EsCompra) { IrAPedido(previo); return; }
                    Avisar("El ajuste #" + previo + " ya está registrado.", true);
                    return;
                }
                AplicarCarrito();
                if (EsCompra)
                {
                    if (!ProveedorId.HasValue) throw new ArgumentException("Seleccioná un proveedor.");
                    var ingreso = new IngresoMercaderia(ProveedorId.Value, SeguridadWeb.UsuarioActual.IdUsuario, null, txtObservaciones.Text)
                    {
                        IdIngreso = PedidoId ?? 0,
                        RevisionPedido = (int?)ViewState["RevisionPedido"] ?? 0
                    };
                    var detalles = Carrito.Rows.Cast<System.Data.DataRow>().Select(r =>
                        new DetalleIngresoMercaderia((int)r["Id"], (decimal)r["Cantidad"], (decimal)r["Costo"])).ToList();
                    int pedido = new IngresoMercaderiaService().GuardarPedido(operacion, ingreso, detalles);
                    Session["Ingreso:" + token] = pedido;
                    IrAPedido(pedido);
                    return;
                }

                var ajuste = Carrito.Rows.Cast<System.Data.DataRow>().Select(r => new dominio.Entidades.Stock.DetalleMovimientoStock
                    { IdProducto = (int)r["Id"], Cantidad = (decimal)r["Cantidad"] }).ToList();
                int id = new MovimientoStockService().RegistrarAjuste(SeguridadWeb.UsuarioActual.IdUsuario,
                    ddlOperacion.SelectedValue == "descontar", txtObservaciones.Text, ajuste);
                Session["Ingreso:" + token] = id;
                Carrito.Clear();
                txtObservaciones.Text = "";
                NuevaOperacion();
                MostrarCarrito();
                Avisar("Ajuste confirmado. El movimiento #" + id + " ya actualizó el stock.", true);
            });
        }

        private void IrAPedido(int id)
        {
            if (!SeguridadWeb.PuedeVerPedidosStock)
            {
                Carrito.Clear();
                ProveedorId = null;
                txtObservaciones.Text = "";
                NuevaOperacion();
                MostrarOperacion();
                Avisar("Pedido #" + id + " guardado en camino.", true);
                return;
            }
            Response.Redirect("PedidosStock.aspx?id=" + id + "&guardado=1", false);
            Context.ApplicationInstance.CompleteRequest();
        }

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
                System.Diagnostics.Trace.TraceError("Error en stock: {0}", ex);
                var sql = ex as System.Data.SqlClient.SqlException;
                string mensaje = ex is ArgumentException || ex is InvalidOperationException ? ex.Message
                    : sql != null && sql.Number >= 50001 && sql.Number <= 50020 ? sql.Message
                    : sql != null && (sql.Number == 2601 || sql.Number == 2627) ? "Ya existe un registro con ese código o CUIT."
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
        private static decimal Numero(string texto, string campo, int decimales)
        {
            decimal valor;
            // Se admite coma o punto decimal, sin separadores de miles.
            if (!decimal.TryParse(texto.Trim().Replace(',', '.'), NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
                CultureInfo.InvariantCulture, out valor) || valor < 0 || valor >= 1000000000000000m || decimal.Round(valor, decimales) != valor)
                throw new ArgumentException(campo + ": ingresá un número no negativo, sin separadores de miles y con hasta " + decimales + " decimales.");
            return valor;
        }
        private static int Id(string valor)
        {
            int id;
            if (!int.TryParse(valor, out id) || id <= 0) throw new ArgumentException("Seleccioná una opción válida.");
            return id;
        }
    }
}
