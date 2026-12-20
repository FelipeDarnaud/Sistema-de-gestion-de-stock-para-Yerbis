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
        protected void Page_Load(object sender, EventArgs e)
        {
            phOperacion.Visible = SeguridadWeb.PuedeRegistrarIngresos || SeguridadWeb.PuedeSumarInventario || SeguridadWeb.PuedeDescontarInventario;
            if (IsPostBack) return;
            Ejecutar(() =>
            {
                CargarListado();
                if (!phOperacion.Visible) return;
                foreach (ListItem opcion in ddlOperacion.Items.Cast<ListItem>().Where(i => !OperacionPermitida(i.Value)).ToList())
                    ddlOperacion.Items.Remove(opcion);
                ViewState["Modo"] = ddlOperacion.SelectedValue;
                phProveedor.Visible = phComprobante.Visible = phCosto.Visible = ddlOperacion.SelectedValue == "ingreso";
                NuevaOperacion();
                CargarOpcionesIngreso();
                MostrarCarrito();
            });
        }
        private static bool OperacionPermitida(string operacion)
        {
            switch (operacion)
            {
                case "ingreso": return SeguridadWeb.PuedeRegistrarIngresos;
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

        private void CargarOpcionesIngreso()
        {
            CargarOpciones(ddlProveedor, new ProveedorService().Listar().Where(p => p.Activo).ToList(), "IdProveedor", "Nombre", "Seleccionar proveedor");
            CargarOpciones(ddlProducto, new ProductoService().Listar().Where(p => p.Activo).Select(p => new { p.IdProducto, Nombre = p.Codigo + " · " + p.Nombre + " · Stock: " + p.StockActual.ToString("0.###") }).ToList(), "IdProducto", "Nombre", "Seleccionar producto");
        }
        protected void Operacion_Changed(object sender, EventArgs e)
        {
            Ejecutar(() => {
                ExigirOperacionHabilitada();
                if (Carrito.Rows.Count > 0)
                {
                    ddlOperacion.SelectedValue = (string)(ViewState["Modo"] ?? "ingreso");
                    throw new ArgumentException("Vaciá la selección antes de cambiar el tipo de operación.");
                }
                ViewState["Modo"] = ddlOperacion.SelectedValue;
                phProveedor.Visible = phComprobante.Visible = phCosto.Visible = ddlOperacion.SelectedValue == "ingreso";
                MostrarCarrito();
            });
        }
        private void MostrarCarrito()
        {
            gvCarrito.Columns[3].Visible = gvCarrito.Columns[4].Visible = ddlOperacion.SelectedValue == "ingreso";
            gvCarrito.DataSource = Carrito; gvCarrito.DataBind();
            litTotal.Text = "Total del ingreso: " + Carrito.Rows.Cast<System.Data.DataRow>().Sum(r => (decimal)r["Subtotal"]).ToString("C2");
            if (ddlOperacion.SelectedValue != "ingreso")
                litTotal.Text = "Unidades a " + (ddlOperacion.SelectedValue == "sumar" ? "sumar: " : "descontar: ") + Carrito.Rows.Cast<System.Data.DataRow>().Sum(r => (decimal)r["Cantidad"]).ToString("0.###");
            btnConfirmar.Enabled = Carrito.Rows.Count > 0;

        }
        protected void Agregar_Click(object sender, EventArgs e)
        {
            Ejecutar(() => {
                ExigirOperacionHabilitada();
                var p = new ProductoService().ObtenerPorId(Id(ddlProducto.SelectedValue));
                if (p == null || !p.Activo) throw new InvalidOperationException("El producto no existe o está inactivo.");
                if (Carrito.Rows.Cast<System.Data.DataRow>().Any(r => (int)r["Id"] == p.IdProducto)) throw new ArgumentException("Ese producto ya está seleccionado. Quitalo de la lista para cambiar la cantidad o el costo.");
                decimal cantidad = Numero(txtCantidad.Text, "Cantidad", 3), costo = ddlOperacion.SelectedValue == "ingreso" ? Numero(txtCosto.Text, "Costo", 2) : 0;
                if (cantidad == 0) throw new ArgumentException("La cantidad debe ser mayor que cero.");
                if (cantidad * costo >= 10000000000000000m) throw new ArgumentException("El subtotal es demasiado grande.");
                Carrito.Rows.Add(p.IdProducto, p.Codigo, p.Nombre, cantidad, costo); MostrarCarrito();
            });
        }
        protected void Carrito_Command(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "QuitarProducto") return;
            Ejecutar(() => { int id = Id(e.CommandArgument.ToString()); var fila = Carrito.Rows.Cast<System.Data.DataRow>().FirstOrDefault(r => (int)r["Id"] == id); if (fila != null) Carrito.Rows.Remove(fila); MostrarCarrito(); });
        }
        protected void Vaciar_Click(object sender, EventArgs e) { Carrito.Clear(); MostrarCarrito(); }
        protected void Confirmar_Click(object sender, EventArgs e)
        {
            Ejecutar(() => {
                ExigirOperacionHabilitada();
                string token = ViewState["Token"] as string;
                if (token == null || Session["Ingreso:" + token] == null) throw new InvalidOperationException("La sesión de este ingreso venció. Recargá la página antes de continuar.");
                int previo = (int)Session["Ingreso:" + token];
                if (previo > 0) { Carrito.Clear(); MostrarCarrito(); CargarListado(); Avisar("Esta operación ya fue registrada con el número " + previo + ". No se volvió a sumar stock.", true); return; }
                int id;
                bool compra = ddlOperacion.SelectedValue == "ingreso";
                if (compra)
                {
                    var ingreso = new dominio.Entidades.Ingresos.IngresoMercaderia(Id(ddlProveedor.SelectedValue), SeguridadWeb.UsuarioActual.IdUsuario, txtComprobante.Text, txtObservaciones.Text);
                    var detalles = Carrito.Rows.Cast<System.Data.DataRow>().Select(r => new dominio.Entidades.Ingresos.DetalleIngresoMercaderia((int)r["Id"], (decimal)r["Cantidad"], (decimal)r["Costo"])).ToList();
                    id = new IngresoMercaderiaService().RegistrarConfirmado(ingreso, detalles);
                }
                else
                {
                    var detalles = Carrito.Rows.Cast<System.Data.DataRow>().Select(r => new dominio.Entidades.Stock.DetalleMovimientoStock { IdProducto = (int)r["Id"], Cantidad = (decimal)r["Cantidad"] }).ToList();
                    id = new MovimientoStockService().RegistrarAjuste(SeguridadWeb.UsuarioActual.IdUsuario, ddlOperacion.SelectedValue == "descontar", txtObservaciones.Text, detalles);
                }
                Session["Ingreso:" + token] = id;
                Carrito.Clear(); txtComprobante.Text = txtObservaciones.Text = ""; NuevaOperacion(); MostrarCarrito();
                gvIngresos.PageIndex = 0; CargarOpcionesIngreso(); CargarListado();
                Avisar((compra ? "Ingreso #" : "Ajuste: movimiento #") + id + " confirmado. El stock y el historial de movimientos ya están actualizados.", true);
            });
        }
        private void CargarListado()
        {
            var proveedores = new ProveedorService().Listar().ToDictionary(p => p.IdProveedor, p => p.Nombre);
            gvIngresos.DataSource = new IngresoMercaderiaService().Listar().OrderByDescending(i => i.Fecha).ThenByDescending(i => i.IdIngreso).Select(i => new {
                Id = i.IdIngreso, i.Fecha, Proveedor = proveedores.ContainsKey(i.IdProveedor) ? proveedores[i.IdProveedor] : "Sin proveedor", Comprobante = i.NumeroComprobante, i.Estado, i.IdMovimiento }).ToList();
            gvIngresos.DataBind();
        }
        protected void gvIngresos_PageIndexChanging(object sender, GridViewPageEventArgs e) { Ejecutar(() => { gvIngresos.PageIndex = e.NewPageIndex; CargarListado(); }); }
        protected void Ingresos_Command(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "VerIngreso" && e.CommandName != "ConfirmarPendiente") return;
            Ejecutar(() => {
                int id = Id(e.CommandArgument.ToString());
                if (e.CommandName == "ConfirmarPendiente")
                {
                    if (!SeguridadWeb.PuedeConfirmarIngresosPendientes)
                        throw new InvalidOperationException("Tu grupo no tiene permiso para confirmar ingresos pendientes.");
                    new IngresoMercaderiaService().Confirmar(id);
                    CargarListado(); CargarOpcionesIngreso();
                    Avisar("Ingreso confirmado y stock actualizado.", true);
                }
                var ingreso = new IngresoMercaderiaService().ObtenerPorId(id);
                if (ingreso == null) throw new InvalidOperationException("El ingreso ya no existe.");
                var productos = new ProductoService().Listar().ToDictionary(p => p.IdProducto);
                var detalles = new DetalleIngresoMercaderiaService().ListarPorIngreso(id).Select(d => new {
                    Codigo = productos.ContainsKey(d.IdProducto) ? productos[d.IdProducto].Codigo : "", Nombre = productos.ContainsKey(d.IdProducto) ? productos[d.IdProducto].Nombre : "Producto no disponible",
                    d.Cantidad, d.CostoUnitario, Subtotal = d.Cantidad * d.CostoUnitario }).ToList();
                gvDetalleIngreso.DataSource = detalles;
                gvDetalleIngreso.DataBind();
                litCostoTotalDetalle.Text = detalles.Sum(d => d.Subtotal).ToString("C2");
                litDetalle.Text = "Ingreso #" + id + " · " + ingreso.Estado; litObservacionesDetalle.Text = ingreso.Observaciones ?? "Sin observaciones"; pnlDetalle.Visible = true;
            });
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
        private void CargarOpciones(DropDownList lista, object datos, string valor, string texto, string primera)
        {
            lista.DataSource = datos; lista.DataValueField = valor; lista.DataTextField = texto; lista.DataBind();
            lista.Items.Insert(0, new ListItem(primera, ""));
        }
    }
}

