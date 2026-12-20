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
    public partial class Proveedores : System.Web.UI.Page
    {

        private int Editando { get { return (int)(ViewState["Editando"] ?? 0); } set { ViewState["Editando"] = value; } }
        protected void Page_Load(object sender, EventArgs e)
        {
            btnNuevo.Visible = SeguridadWeb.PuedeAgregarProveedores;
            if (!IsPostBack) Ejecutar(CargarListado);
        }
        private void CargarListado()
        {
            var lista = new ProveedorService().Listar();
            litTotal.Text = lista.Count.ToString(); litActivos.Text = lista.Count(p => p.Activo).ToString();
            litCompras.Text = new IngresoMercaderiaService().Listar().Count(i => i.Estado == "Confirmado").ToString();
            gvProveedores.DataSource = lista.Where(p => (Contiene(p.Nombre, txtBuscar.Text.Trim()) || Contiene(p.CUIT, txtBuscar.Text.Trim()) || Contiene(p.Telefono, txtBuscar.Text.Trim()))
                && (ddlFiltroEstado.SelectedValue == "" || p.Activo == (ddlFiltroEstado.SelectedValue == "activo")))
                .Select(p => new { Id = p.IdProveedor, p.Nombre, p.CUIT, p.Telefono, p.Email, p.Activo, Estado = p.Activo ? "Activo" : "Inactivo" }).ToList();
            gvProveedores.DataBind();
        }
        protected void Buscar_Click(object sender, EventArgs e) { Ejecutar(() => { gvProveedores.PageIndex = 0; CargarListado(); }); }
        protected void Limpiar_Click(object sender, EventArgs e) { txtBuscar.Text = ""; ddlFiltroEstado.SelectedIndex = 0; Buscar_Click(sender, e); }
        protected void gvProveedores_PageIndexChanging(object sender, GridViewPageEventArgs e) { Ejecutar(() => { gvProveedores.PageIndex = e.NewPageIndex; CargarListado(); }); }
        protected void Nuevo_Click(object sender, EventArgs e)
        {
            Ejecutar(() =>
            {
                if (!SeguridadWeb.PuedeAgregarProveedores)
                    throw new InvalidOperationException("Tu grupo no tiene permiso para agregar proveedores.");
                Editando = 0; litTitulo.Text = "Nuevo proveedor";
                txtNombre.Text = txtCuit.Text = txtTelefono.Text = txtEmail.Text = txtDireccion.Text = "";
                IniciarEdicion(); pnlEdicion.Visible = true; txtNombre.Focus(); pnlDetalle.Visible = false;
            });
        }
        protected void Proveedores_Command(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "EditarProveedor" && e.CommandName != "DesactivarProveedor" && e.CommandName != "ActivarProveedor" && e.CommandName != "DetalleProveedor") return;
            Ejecutar(() => {
                if (e.CommandName == "EditarProveedor" && !SeguridadWeb.PuedeEditarProveedores)
                    throw new InvalidOperationException("Tu grupo no tiene permiso para editar proveedores.");
                if (e.CommandName == "ActivarProveedor" && !SeguridadWeb.PuedeActivarProveedores)
                    throw new InvalidOperationException("Tu grupo no tiene permiso para activar proveedores.");
                if (e.CommandName == "DesactivarProveedor" && !SeguridadWeb.PuedeDesactivarProveedores)
                    throw new InvalidOperationException("Tu grupo no tiene permiso para desactivar proveedores.");
                var servicio = new ProveedorService(); var p = servicio.ObtenerPorId(Id(e.CommandArgument.ToString()));
                if (p == null) throw new InvalidOperationException("El proveedor ya no existe.");
                if (e.CommandName == "ActivarProveedor")
                {
                    servicio.Activar(p.IdProveedor);
                    pnlEdicion.Visible = false;
                    CargarListado();
                    Avisar("Proveedor activado.", true);
                    return;
                }
                if (e.CommandName == "DesactivarProveedor") { servicio.Desactivar(p.IdProveedor); pnlEdicion.Visible = false; CargarListado(); Avisar("Proveedor desactivado.", true); return; }
                if (e.CommandName == "DetalleProveedor")
                {
                    var detalles = new DetalleIngresoMercaderiaService();
                    var compras = new IngresoMercaderiaService().Listar().Where(i => i.IdProveedor == p.IdProveedor)
                        .Select(i => new { Id = i.IdIngreso, i.Fecha, Comprobante = i.NumeroComprobante, i.Estado,
                            Total = detalles.ListarPorIngreso(i.IdIngreso).Sum(d => d.Cantidad * d.CostoUnitario) }).ToList();
                    litDetalle.Text = "Compras de " + p.Nombre; litDireccion.Text = p.Direccion ?? "Sin dirección registrada";
                    litTotalComprado.Text = "Total confirmado: " + compras.Where(i => i.Estado == "Confirmado").Sum(i => i.Total).ToString("C2");
                    gvCompras.DataSource = compras; gvCompras.DataBind(); pnlDetalle.Visible = true; pnlEdicion.Visible = false; return;
                }
                Editando = p.IdProveedor; litTitulo.Text = "Editar proveedor";
                txtNombre.Text = p.Nombre; txtCuit.Text = p.CUIT; txtTelefono.Text = p.Telefono; txtEmail.Text = p.Email; txtDireccion.Text = p.Direccion;
                IniciarEdicion(); pnlEdicion.Visible = true; txtNombre.Focus(); pnlDetalle.Visible = false;
            });
        }
        protected void Guardar_Click(object sender, EventArgs e)
        {
            Ejecutar(() => {
                var servicio = new ProveedorService();
                if (Editando == 0 && !SeguridadWeb.PuedeAgregarProveedores)
                    throw new InvalidOperationException("Tu grupo no tiene permiso para agregar proveedores.");
                if (Editando != 0 && !SeguridadWeb.PuedeEditarProveedores)
                    throw new InvalidOperationException("Tu grupo no tiene permiso para editar proveedores.");
                ValidarEdicion(); var p = Editando == 0 ? new dominio.Entidades.Proveedores.Proveedor() : servicio.ObtenerPorId(Editando);
                if (p == null) throw new InvalidOperationException("El proveedor ya no existe.");
                p.Nombre = txtNombre.Text; p.CUIT = txtCuit.Text; p.Telefono = txtTelefono.Text; p.Email = txtEmail.Text; p.Direccion = txtDireccion.Text;
                if (Editando == 0) servicio.Agregar(p); else servicio.Modificar(p);
                FinalizarEdicion();
                pnlEdicion.Visible = false; gvProveedores.PageIndex = 0; CargarListado(); Avisar("Proveedor guardado en la base de datos.", true);
            });
        }
        protected void Cancelar_Click(object sender, EventArgs e) { pnlEdicion.Visible = false; }

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);
            if (Session["ClaveFormularios"] == null) Session["ClaveFormularios"] = Guid.NewGuid().ToString("N");
            ViewStateUserKey = (string)Session["ClaveFormularios"];
        }
        private void IniciarEdicion()
        {
            string token = Guid.NewGuid().ToString("N"); ViewState["EdicionToken"] = token;
            Session["Edicion:" + token] = false;
        }
        private void ValidarEdicion()
        {
            string token = ViewState["EdicionToken"] as string;
            if (token == null || Session["Edicion:" + token] == null)
                throw new InvalidOperationException("La sesión del formulario venció. Volvé a abrirlo.");
            if ((bool)Session["Edicion:" + token])
                throw new InvalidOperationException("Este formulario ya fue guardado. No se duplicó el registro.");
        }
        private void FinalizarEdicion() { Session["Edicion:" + (string)ViewState["EdicionToken"]] = true; }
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
        private static bool Contiene(string texto, string filtro)
        { return (texto ?? "").IndexOf(filtro, StringComparison.OrdinalIgnoreCase) >= 0; }
    }
}

