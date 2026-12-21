using System;
using System.Linq;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI.WebControls;
using negocio.Servicios.Productos;
using negocio.Servicios.Proveedores;
using negocio.Servicios.Ingresos;
using negocio.Servicios.Ventas;
using negocio.Servicios.Stock;
using negocio.Servicios.Seguridad;

namespace GestionDeStock.Paginas
{
    public partial class Movimientos : System.Web.UI.Page
    {

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) Ejecutar(() => { CargarOpciones(ddlTipo, new TipoMovimientoService().Listar(), "IdTipoMovimiento", "Nombre", "Todos los tipos"); CargarListado(); });
        }
        private void CargarListado()
        {
            DateTime desde = DateTime.MinValue, hasta = DateTime.MaxValue;
            if (txtDesde.Text != "" && !DateTime.TryParseExact(txtDesde.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out desde)) throw new ArgumentException("La fecha desde no es válida.");
            if (txtHasta.Text != "" && !DateTime.TryParseExact(txtHasta.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out hasta)) throw new ArgumentException("La fecha hasta no es válida.");
            if (desde > hasta) throw new ArgumentException("La fecha desde no puede ser posterior a la fecha hasta.");
            var tipos = new TipoMovimientoService().Listar().ToDictionary(t => t.IdTipoMovimiento, t => t.Nombre);
            var usuarios = new UsuarioService().Listar().ToDictionary(u => u.IdUsuario, u => u.Nombre + " " + u.Apellido);
            var ingresos = new IngresoMercaderiaService().Listar();
            var comprasRecibidas = ingresos.Where(i => i.IdMovimiento.HasValue).ToDictionary(i => i.IdMovimiento.Value, i => i.IdIngreso);
            var proveedores = new ProveedorService().Listar().ToDictionary(p => p.IdProveedor, p => p.Nombre);
            var movimientos = new MovimientoStockService().Listar().Select(m => new
            {
                MovimientoId = (int?)m.IdMovimiento,
                PedidoId = comprasRecibidas.TryGetValue(m.IdMovimiento, out int pedido) ? (int?)pedido : null,
                m.Fecha, m.Estado, m.Motivo, Usuario = m.IdUsuario, TipoId = m.IdTipoMovimiento.ToString(),
                Tipo = tipos.TryGetValue(m.IdTipoMovimiento, out string tipo) ? tipo : "Sin tipo"
            });
            string tipoEntrada = tipos.Where(t => t.Value == "Entrada").Select(t => t.Key.ToString()).FirstOrDefault();
            var pedidosSinMovimiento = ingresos.Where(i => !i.IdMovimiento.HasValue && i.Estado != "Confirmado").Select(i => new
            {
                MovimientoId = (int?)null, PedidoId = (int?)i.IdIngreso,
                i.Fecha, i.Estado, Motivo = "Compra a " + (proveedores.TryGetValue(i.IdProveedor, out string proveedor) ? proveedor : "proveedor #" + i.IdProveedor),
                Usuario = i.IdUsuario, TipoId = tipoEntrada, Tipo = "Entrada"
            });
            var lista = movimientos.Concat(pedidosSinMovimiento).Where(m =>
                m.Fecha.Date >= desde.Date && m.Fecha.Date <= hasta.Date &&
                (ddlTipo.SelectedValue == "" || m.TipoId == ddlTipo.SelectedValue) &&
                (ddlEstado.SelectedValue == "" || m.Estado == ddlEstado.SelectedValue))
                .OrderByDescending(m => m.Fecha).ThenByDescending(m => m.MovimientoId ?? m.PedidoId).ToList();
            litTotal.Text = lista.Count.ToString();
            litConfirmados.Text = lista.Count(m => m.Estado == "Confirmado").ToString();
            litPendientes.Text = lista.Count(m => m.Estado == "Pendiente").ToString();
            gvMovimientos.DataSource = lista.Select(m => new {
                Id = m.MovimientoId, m.PedidoId, m.Fecha, m.Motivo, m.Tipo, EstadoInterno = m.Estado,
                Referencia = m.PedidoId.HasValue ? "Pedido #" + m.PedidoId : "#" + m.MovimientoId,
                Estado = m.Estado == "Pendiente" ? "En proceso" : m.Estado == "Anulado" ? "Cancelado" : m.Estado,
                Responsable = usuarios.TryGetValue(m.Usuario, out string usuario) ? usuario.Trim() : "Sin responsable"
            }).ToList();
            gvMovimientos.DataBind();
        }
        protected void Buscar_Click(object sender, EventArgs e) { Ejecutar(() => { gvMovimientos.PageIndex = 0; pnlDetalle.Visible = false; CargarListado(); }); }
        protected void Limpiar_Click(object sender, EventArgs e) { txtDesde.Text = txtHasta.Text = ""; ddlTipo.SelectedIndex = ddlEstado.SelectedIndex = 0; Buscar_Click(sender, e); }
        protected void gvMovimientos_PageIndexChanging(object sender, GridViewPageEventArgs e) { Ejecutar(() => { gvMovimientos.PageIndex = e.NewPageIndex; CargarListado(); }); }
        protected void Movimientos_Command(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "VerMovimiento") return;
            if (!SeguridadWeb.PuedeVerDetalleMovimientos)
                throw new System.Web.HttpException(403, "Tu grupo no puede consultar el detalle de los movimientos.");
            Ejecutar(() => {
                pnlDetalle.Visible = false;
                int id = Id(e.CommandArgument.ToString()); var m = new MovimientoStockService().ObtenerPorId(id);
                if (m == null) throw new InvalidOperationException("El movimiento ya no existe.");
                var productos = new ProductoService().Listar().ToDictionary(p => p.IdProducto);
                gvDetalles.DataSource = new DetalleMovimientoStockService().ListarPorMovimiento(id).Select(d => new {
                    Codigo = productos.ContainsKey(d.IdProducto) ? productos[d.IdProducto].Codigo : "", Nombre = productos.ContainsKey(d.IdProducto) ? productos[d.IdProducto].Nombre : "Producto no disponible",
                    d.Cantidad, d.StockAnterior, d.StockPosterior }).ToList(); gvDetalles.DataBind();
                CargarImporte(id);
                litDetalle.Text = "Movimiento #" + id + " · " + m.Estado; litObservaciones.Text = m.Observaciones ?? "Sin observaciones"; pnlDetalle.Visible = true;
            });
        }

        private void CargarImporte(int idMovimiento)
        {
            pnlImporte.Visible = false;
            litImporte.Text = "";

            var venta = new VentaService().Listar().FirstOrDefault(v => v.IdMovimiento == idMovimiento);
            if (venta != null)
            {
                litImporte.Text = "Total de la venta: " + venta.Total.ToString("C2");
                pnlImporte.Visible = true;
                return;
            }

            var ingreso = new IngresoMercaderiaService().Listar()
                .FirstOrDefault(i => i.IdMovimiento == idMovimiento);
            if (ingreso != null)
            {
                decimal costoTotal = new DetalleIngresoMercaderiaService().ListarPorIngreso(ingreso.IdIngreso)
                    .Sum(d => d.Cantidad * d.CostoUnitario);
                litImporte.Text = "Costo total del ingreso: " + costoTotal.ToString("C2");
                pnlImporte.Visible = true;
            }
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

