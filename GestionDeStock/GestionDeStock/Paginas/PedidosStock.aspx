<%@ Page Language="C#" MasterPageFile="~/Paginas/SiteMaster.master" Culture="es-AR" Title="Pedidos de stock" %>
<%@ Import Namespace="GestionDeStock" %>
<%@ Import Namespace="dominio.Entidades.Ingresos" %>
<%@ Import Namespace="negocio.Servicios.Ingresos" %>
<%@ Import Namespace="negocio.Servicios.Productos" %>
<%@ Import Namespace="negocio.Servicios.Proveedores" %>
<%@ Import Namespace="negocio.Servicios.Stock" %>
<script runat="server">
    private readonly IngresoMercaderiaService ingresos = new IngresoMercaderiaService();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack) return;
        Ejecutar(() =>
        {
            Cargar();
            if (Request.QueryString["guardado"] == "1")
                Avisar("Pedido guardado en «En camino». Las unidades se suman al confirmar la recepción.", true);
            else if (Request.QueryString["recibido"] == "1")
                Avisar("Recepción confirmada. Se actualizó el stock.", true);
            else if (Request.QueryString["cancelado"] == "1")
                Avisar("Pedido cancelado. Podés consultarlo en Movimientos de stock.", true);
        });
    }

    private void Cargar()
    {
        var proveedores = new ProveedorService().Listar().ToDictionary(p => p.IdProveedor, p => p.Nombre);
        DateTime hoy = DateTime.Today;
        var recepciones = new MovimientoStockService().Listar().Where(m => m.Fecha.Date == hoy)
            .ToDictionary(m => m.IdMovimiento, m => m.Fecha);
        var items = ingresos.Listar().Select(i => new
        {
            Id = i.IdIngreso,
            i.Estado,
            i.Fecha,
            Revision = i.RevisionPedido,
            Observaciones = i.Observaciones,
            Proveedor = proveedores.TryGetValue(i.IdProveedor, out string proveedor) ? proveedor : "Proveedor #" + i.IdProveedor,
            Recibido = i.IdMovimiento.HasValue && recepciones.TryGetValue(i.IdMovimiento.Value, out DateTime fecha)
                ? (DateTime?)fecha : null
        }).ToList();
        var pendientes = items.Where(i => i.Estado == "Pendiente").OrderBy(i => i.Id).ToList();
        var recibidos = items.Where(i => i.Estado == "Confirmado" && i.Recibido.HasValue)
            .OrderByDescending(i => i.Recibido).ThenByDescending(i => i.Id).ToList();
        grupos.DataSource = new[]
        {
            new { Titulo = "En camino", Tono = "espera", Pedidos = pendientes },
            new { Titulo = "Recibidos hoy", Tono = "bien", Pedidos = recibidos }
        };
        grupos.DataBind();

        if (!SeguridadWeb.PuedeVerDetallePedidosStock || !int.TryParse(Request.QueryString["id"], out int id)) return;
        var pedido = items.SingleOrDefault(i => i.Id == id);
        if (pedido == null) return;
        ficha.Visible = true;
        tituloDetalle.Text = "Pedido #" + pedido.Id + " · " + pedido.Proveedor + " · " +
            (pedido.Estado == "Pendiente" ? "En proceso" : pedido.Estado == "Confirmado" ? "Confirmado" : "Cancelado");
        observaciones.Text = pedido.Observaciones;
        var productos = new ProductoService().Listar().ToDictionary(p => p.IdProducto);
        var filas = new DetalleIngresoMercaderiaService().ListarPorIngreso(id).Select(d => new {
            Producto = productos.TryGetValue(d.IdProducto, out var producto) ? producto.Codigo + " · " + producto.Nombre : "#" + d.IdProducto,
            d.Cantidad, d.CostoUnitario, Subtotal = d.Cantidad * d.CostoUnitario
        }).ToList();
        detalle.DataSource = filas;
        detalle.DataBind();
        total.Text = filas.Sum(d => d.Subtotal).ToString("C2");
    }

    protected void Recibir_Command(object sender, CommandEventArgs e)
    {
        bool cancelar = e.CommandName == "Cancelar";
        if (cancelar ? !SeguridadWeb.PuedeCancelarPedidosStock : !SeguridadWeb.PuedeConfirmarIngresosPendientes)
            throw new HttpException(403, "Tu grupo no tiene permiso para esta acción.");
        string[] partes = Convert.ToString(e.CommandArgument).Split(':');
        if (partes.Length != 2 || !int.TryParse(partes[0], out int id) || !int.TryParse(partes[1], out int revision)) return;
        Ejecutar(() =>
        {
            if (cancelar) ingresos.CancelarPedido(id, revision);
            else ingresos.Confirmar(id, revision);
            Response.Redirect("PedidosStock.aspx?id=" + id + (cancelar ? "&cancelado=1" : "&recibido=1"), false);
            Context.ApplicationInstance.CompleteRequest();
        });
    }

    private void Ejecutar(Action accion)
    {
        try { accion(); }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.TraceError("Pedidos de stock: {0}", ex);
            var sql = ex as System.Data.SqlClient.SqlException;
            Avisar(ex is ArgumentException || ex is InvalidOperationException ? ex.Message
                : sql != null && sql.Number >= 50001 && sql.Number <= 50020 ? sql.Message
                : "No se pudo completar la operación. Volvé a revisar el pedido.", false);
        }
    }

    private void Avisar(string texto, bool correcto)
    {
        mensaje.Visible = true;
        mensaje.CssClass = correcto ? "alert alert-success" : "alert alert-warning";
        textoMensaje.Text = texto;
    }
</script>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <div class="d-flex align-items-center justify-content-between flex-wrap gap-2 mb-4">
        <h1 class="h3 mb-0">Pedidos de stock</h1>
        <% if (SeguridadWeb.PuedeVerIngresos && SeguridadWeb.PuedeRegistrarIngresos) { %>
            <a class="btn btn-success" href="IngresoStock.aspx">Nuevo pedido</a>
        <% } %>
    </div>

    <asp:Panel ID="mensaje" runat="server" Visible="false" role="status">
        <asp:Literal ID="textoMensaje" runat="server" Mode="Encode" />
    </asp:Panel>
    <asp:Panel ID="ficha" runat="server" Visible="false" CssClass="card mb-4">
        <div class="card-body">
            <div class="d-flex justify-content-between align-items-center flex-wrap gap-2 mb-2">
                <h2 class="h5"><asp:Literal ID="tituloDetalle" runat="server" Mode="Encode" /></h2>
                <a href="PedidosStock.aspx" class="btn btn-sm btn-outline-secondary">Cerrar detalle</a>
            </div>
            <p><asp:Literal ID="observaciones" runat="server" Mode="Encode" /></p>
            <div class="table-responsive">
                <asp:GridView ID="detalle" runat="server" AutoGenerateColumns="false" CssClass="table" GridLines="None">
                    <Columns>
                        <asp:BoundField DataField="Producto" HeaderText="Producto" />
                        <asp:BoundField DataField="Cantidad" HeaderText="Cantidad" DataFormatString="{0:0.###}" />
                        <asp:BoundField DataField="CostoUnitario" HeaderText="Costo unitario" DataFormatString="{0:C2}" />
                        <asp:BoundField DataField="Subtotal" HeaderText="Subtotal" DataFormatString="{0:C2}" />
                    </Columns>
                </asp:GridView>
            </div>
            <p class="fw-semibold mb-0">Costo total: <asp:Literal ID="total" runat="server" Mode="Encode" /></p>
        </div>
    </asp:Panel>

    <asp:Repeater ID="grupos" runat="server">
        <ItemTemplate>
            <section class='pedido-columna pedido-columna--<%#: Eval("Tono") %> mb-4'>
                <h2 class="h5 mb-3"><%#: Eval("Titulo") %> (<%#: ((System.Collections.ICollection)Eval("Pedidos")).Count %>)</h2>
                <asp:PlaceHolder runat="server" Visible='<%# ((System.Collections.ICollection)Eval("Pedidos")).Count == 0 %>'>
                    <p class="border rounded p-3 text-secondary">No hay pedidos en esta lista.</p>
                </asp:PlaceHolder>
                <asp:Repeater runat="server" DataSource='<%# Eval("Pedidos") %>'>
                    <ItemTemplate>
                        <article class="card pedido-fila mb-2">
                            <div class="card-body d-flex justify-content-between align-items-center gap-3 flex-wrap">
                                <div>
                                    <asp:HyperLink runat="server" CssClass="fw-semibold text-decoration-none"
                                        Visible='<%# SeguridadWeb.PuedeVerDetallePedidosStock %>' NavigateUrl='<%# Eval("Id", "PedidosStock.aspx?id={0}") %>'>
                                        #<%#: Eval("Id") %> · <%#: Eval("Proveedor") %></asp:HyperLink>
                                    <asp:PlaceHolder runat="server" Visible='<%# !SeguridadWeb.PuedeVerDetallePedidosStock %>'>
                                        <strong>#<%#: Eval("Id") %> · <%#: Eval("Proveedor") %></strong>
                                    </asp:PlaceHolder>
                                    <span class='<%# (string)Eval("Estado") == "Pendiente" ? "estado estado--espera" : "estado estado--bien" %>'><%#: (string)Eval("Estado") == "Pendiente" ? "En camino" : "Recibido" %></span>
                                    <div class="small text-secondary"><%#: Eval("Recibido") == null ? "Solicitado el " + Eval("Fecha", "{0:dd/MM/yyyy HH:mm}") : "Recibido a las " + Eval("Recibido", "{0:HH:mm}") %></div>
                                </div>
                                <div class="d-flex gap-2 flex-wrap">
                                    <asp:HyperLink runat="server" Text="Editar pedido" CssClass="btn btn-sm btn-outline-secondary"
                                        Visible='<%# (string)Eval("Estado") == "Pendiente" && SeguridadWeb.PuedeEditarPedidosStock %>'
                                        NavigateUrl='<%# Eval("Id", "IngresoStock.aspx?editar={0}") %>' />
                                    <asp:LinkButton runat="server" Text="Marcar como recibido" CssClass="btn btn-sm btn-success"
                                        Visible='<%# (string)Eval("Estado") == "Pendiente" && SeguridadWeb.PuedeConfirmarIngresosPendientes %>'
                                        CommandArgument='<%# Eval("Id") + ":" + Eval("Revision") %>' OnCommand="Recibir_Command"
                                        OnClientClick="return confirm('¿Confirmar la recepción y sumar las unidades al stock?');" />
                                    <asp:LinkButton runat="server" Text="Cancelar pedido" CssClass="btn btn-sm btn-outline-danger"
                                        Visible='<%# (string)Eval("Estado") == "Pendiente" && SeguridadWeb.PuedeCancelarPedidosStock %>'
                                        CommandName="Cancelar" CommandArgument='<%# Eval("Id") + ":" + Eval("Revision") %>' OnCommand="Recibir_Command"
                                        OnClientClick="return confirm('¿Cancelar este pedido en camino? El stock seguirá igual.');" />
                                </div>
                            </div>
                        </article>
                    </ItemTemplate>
                </asp:Repeater>
            </section>
        </ItemTemplate>
    </asp:Repeater>
    <% if (SeguridadWeb.PuedeVerMovimientos) { %><a href="Movimientos.aspx" class="link-secondary">Ver movimientos de stock</a><% } %>
</asp:Content>
