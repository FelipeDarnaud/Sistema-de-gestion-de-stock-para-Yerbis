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
    public partial class Productos : System.Web.UI.Page
    {

        private int Editando { get { return (int)(ViewState["Editando"] ?? 0); } set { ViewState["Editando"] = value; } }
        protected void Page_Load(object sender, EventArgs e)
        {
            btnNuevo.Visible = SeguridadWeb.PuedeAgregarProductos;
            if (!IsPostBack) Ejecutar(() => {
                CargarOpciones(ddlFiltroCategoria, new CategoriaService().Listar(), "IdCategoria", "Nombre", "Todas las categorías");

            });
        }
        protected override void OnPreRender(EventArgs e)
        {
            Response.Cache.SetNoStore();
            try
            {
                // El listado se consulta después de procesar los eventos y sus cambios.
                CargarListado();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Error al cargar productos: {0}", ex);
                gvProductos.DataSource = null;
                gvProductos.DataBind();
                litTotal.Text = litActivos.Text = litBajo.Text = "—";
                litResultados.Text = "";
                if (!pnlMensaje.Visible)
                    Avisar("No se pudo actualizar el listado de productos. Volvé a cargar la página.", false);
            }
            base.OnPreRender(e);
        }

        private void CargarListado()
        {
            var productos = new ProductoService().Listar();
            var categorias = new CategoriaService().Listar().ToDictionary(c => c.IdCategoria, c => c.Nombre);
            litTotal.Text = productos.Count.ToString();
            litActivos.Text = productos.Count(p => p.Activo).ToString();
            litBajo.Text = productos.Count(p => p.Activo && p.StockActual <= p.StockMinimo).ToString();
            var lista = productos.Where(p => (Contiene(p.Nombre, txtBuscar.Text.Trim()) || Contiene(p.Codigo, txtBuscar.Text.Trim()))
                && (ddlFiltroCategoria.SelectedValue == "" || p.IdCategoria.ToString() == ddlFiltroCategoria.SelectedValue)
                && (ddlFiltroEstado.SelectedValue == "" || p.Activo == (ddlFiltroEstado.SelectedValue == "activo"))
                && (ddlStock.SelectedValue == "" || ddlStock.SelectedValue == "normal" && p.StockActual > p.StockMinimo
                    || ddlStock.SelectedValue == "bajo" && p.StockActual <= p.StockMinimo || ddlStock.SelectedValue == "cero" && p.StockActual <= 0))
                .OrderBy(p => NumeroCodigoYerbis(p.Codigo) ?? int.MaxValue)
                .ThenBy(p => p.Codigo, StringComparer.OrdinalIgnoreCase)
                .Select(p => new { Id = p.IdProducto, p.Codigo, p.Nombre, Categoria = categorias.ContainsKey(p.IdCategoria) ? categorias[p.IdCategoria] : "Sin categoría",
                    p.StockActual, p.StockMinimo, p.PrecioVentaActual, p.Activo,
                    Estado = !p.Activo ? "Inactivo" : p.StockActual < 0 ? "Faltante" : p.StockActual == 0 ? "Sin stock" : p.StockActual <= p.StockMinimo ? "Stock bajo" : "Stock suficiente" }).ToList();
            litResultados.Text = lista.Count + " productos encontrados";
            int ultimaPagina = Math.Max(0, (lista.Count - 1) / gvProductos.PageSize);
            gvProductos.PageIndex = Math.Min(gvProductos.PageIndex, ultimaPagina);
            gvProductos.DataSource = lista;
            gvProductos.DataBind();
        }
        private static int? NumeroCodigoYerbis(string codigo)
        {
            if (string.IsNullOrEmpty(codigo) || codigo.Length < 2 ||
                !codigo.StartsWith("Y", StringComparison.OrdinalIgnoreCase))
                return null;

            int numero;
            return int.TryParse(codigo.Substring(1), NumberStyles.None, CultureInfo.InvariantCulture, out numero)
                ? (int?)numero : null;
        }

        protected void Buscar_Click(object sender, EventArgs e) { pnlMensaje.Visible = false; gvProductos.PageIndex = 0; }
        protected void Limpiar_Click(object sender, EventArgs e) { txtBuscar.Text = ""; ddlFiltroCategoria.SelectedIndex = ddlFiltroEstado.SelectedIndex = ddlStock.SelectedIndex = 0; Buscar_Click(sender, e); }
        protected void gvProductos_PageIndexChanging(object sender, GridViewPageEventArgs e) { pnlMensaje.Visible = false; gvProductos.PageIndex = e.NewPageIndex; }
        protected void Nuevo_Click(object sender, EventArgs e)
        {
            Ejecutar(() => {
                if (!SeguridadWeb.PuedeAgregarProductos)
                    throw new InvalidOperationException("Tu grupo no tiene permiso para agregar productos.");
                Editando = 0; litTitulo.Text = "Nuevo producto";
                txtCodigo.Text = new ProductoService().ObtenerProximoCodigo();
                txtNombre.Text = txtDescripcion.Text = "";
                txtPrecio.Text = txtCosto.Text = txtMinimo.Text = "0";
                CargarOpciones(ddlCategoria, new CategoriaService().Listar().Where(c => c.Activo).ToList(), "IdCategoria", "Nombre", "Seleccionar categoría");
                IniciarEdicion(); pnlEdicion.Visible = true; txtNombre.Focus();
            });
        }
        protected void Productos_Command(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "EditarProducto" && e.CommandName != "DesactivarProducto" && e.CommandName != "ActivarProducto") return;
            Ejecutar(() => {
                if (e.CommandName == "EditarProducto" && !SeguridadWeb.PuedeEditarProductos)
                    throw new InvalidOperationException("Tu grupo no tiene permiso para editar productos.");
                if (e.CommandName == "ActivarProducto" && !SeguridadWeb.PuedeActivarProductos)
                    throw new InvalidOperationException("Tu grupo no tiene permiso para activar productos.");
                if (e.CommandName == "DesactivarProducto" && !SeguridadWeb.PuedeDesactivarProductos)
                    throw new InvalidOperationException("Tu grupo no tiene permiso para desactivar productos.");
                var servicio = new ProductoService(); var p = servicio.ObtenerPorId(Id(e.CommandArgument.ToString()));
                if (p == null) throw new InvalidOperationException("El producto ya no existe.");
                if (e.CommandName == "DesactivarProducto") { servicio.Desactivar(p.IdProducto); pnlEdicion.Visible = false; Avisar("Producto desactivado.", true); return; }
                if (e.CommandName == "ActivarProducto")
                {
                    servicio.Activar(p.IdProducto);
                    pnlEdicion.Visible = false;
                    Avisar("Producto activado.", true);
                    return;
                }

                Editando = p.IdProducto; litTitulo.Text = "Editar producto";
                txtCodigo.Text = p.Codigo; txtNombre.Text = p.Nombre; txtDescripcion.Text = p.Descripcion;
                txtPrecio.Text = p.PrecioVentaActual.ToString("0.00"); txtCosto.Text = p.CostoActual.ToString("0.00"); txtMinimo.Text = p.StockMinimo.ToString("0.###");
                CargarOpciones(ddlCategoria, new CategoriaService().Listar().Where(c => c.Activo).ToList(), "IdCategoria", "Nombre", "Seleccionar categoría");
                if (ddlCategoria.Items.FindByValue(p.IdCategoria.ToString()) != null) ddlCategoria.SelectedValue = p.IdCategoria.ToString();
                IniciarEdicion(); pnlEdicion.Visible = true; txtNombre.Focus();
            });
        }
        protected void Guardar_Click(object sender, EventArgs e)
        {
            Ejecutar(() => {
                var servicio = new ProductoService();
                if (Editando == 0 && !SeguridadWeb.PuedeAgregarProductos)
                    throw new InvalidOperationException("Tu grupo no tiene permiso para agregar productos.");
                if (Editando != 0 && !SeguridadWeb.PuedeEditarProductos)
                    throw new InvalidOperationException("Tu grupo no tiene permiso para editar productos.");
                ValidarEdicion(); var p = Editando == 0 ? new dominio.Entidades.Productos.Producto() : servicio.ObtenerPorId(Editando);
                if (p == null) throw new InvalidOperationException("El producto ya no existe.");
                p.Nombre = txtNombre.Text; p.Descripcion = txtDescripcion.Text; p.IdCategoria = Id(ddlCategoria.SelectedValue);
                p.PrecioVentaActual = Numero(txtPrecio.Text, "Precio", 2); p.CostoActual = Numero(txtCosto.Text, "Costo", 2); p.StockMinimo = Numero(txtMinimo.Text, "Stock mínimo", 3);
                bool nuevo = Editando == 0;
                string codigo = p.Codigo;
                if (nuevo)
                    codigo = servicio.AgregarConCodigoCorrelativo(p);
                else
                    servicio.Modificar(p);

                FinalizarEdicion();
                pnlEdicion.Visible = false;
                gvProductos.PageIndex = 0;
                Avisar("Producto " + codigo + " guardado.", true);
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
        private static bool Contiene(string texto, string filtro)
        { return (texto ?? "").IndexOf(filtro, StringComparison.OrdinalIgnoreCase) >= 0; }
        private void CargarOpciones(DropDownList lista, object datos, string valor, string texto, string primera)
        {
            lista.DataSource = datos; lista.DataValueField = valor; lista.DataTextField = texto; lista.DataBind();
            lista.Items.Insert(0, new ListItem(primera, ""));
        }
    }
}

