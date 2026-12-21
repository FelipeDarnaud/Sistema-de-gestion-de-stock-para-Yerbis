<%@ Page Language="C#" MasterPageFile="~/Paginas/SiteMaster.master" Culture="es-AR" Title="Pedidos" %>
<%@ Import Namespace="GestionDeStock" %>
<%@ Import Namespace="dominio.Entidades.Ventas" %>
<%@ Import Namespace="negocio.Servicios.Ventas" %>
<%@ Import Namespace="negocio.Servicios.Productos" %>
<script runat="server">
    private readonly PedidoVentaService servicio = new PedidoVentaService();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack) return;
        Cargar();
        if (Request.QueryString["editado"] == "1")
        {
            mensaje.CssClass = "alert alert-success";
            textoMensaje.Text = "Cambios guardados. El pedido sigue en preparación.";
            mensaje.Visible = true;
        }
    }

    private void Cargar()
    {
        var pedidos = servicio.Listar();
        var etapas = new[] {
            new { Etapa = EtapaPedido.Preparacion, Nombre = "En preparación", Tono = "espera" },
            new { Etapa = EtapaPedido.Armado, Nombre = "Armados", Tono = "info" },
            new { Etapa = EtapaPedido.Entregado, Nombre = "Enviados y retirados", Tono = "bien" }
        };
        grupos.DataSource = etapas.Select(e => new {
            e.Nombre, e.Tono,
            Pedidos = (e.Etapa == EtapaPedido.Entregado
                ? pedidos.Where(p => p.Etapa == e.Etapa).OrderByDescending(p => p.IdVenta)
                : pedidos.Where(p => p.Etapa == e.Etapa).OrderBy(p => p.IdVenta)).ToList()
        });
        grupos.DataBind();

        if (!SeguridadWeb.PuedeVerDetallePedidosVentas || !int.TryParse(Request.QueryString["id"], out int id)) return;
        var pedido = pedidos.SingleOrDefault(p => p.IdVenta == id);
        if (pedido == null) return;

        ficha.Visible = true;
        titulo.Text = "Pedido #" + pedido.IdVenta + " · " + pedido.Cliente;
        contacto.Text = (pedido.Envio ? "Envío a " + pedido.Direccion + ", " + pedido.Localidad +
            " · Horarios: " + pedido.Horario : "Retiro") + " · Teléfono: " + pedido.Telefono;
        decimal diferencia = pedido.Total - pedido.Cobrado;
        pago.Text = pedido.FormaPago + " · Total: " + pedido.Total.ToString("C2") +
            " · Cobrado: " + pedido.Cobrado.ToString("C2") +
            (diferencia > 0 ? " · Saldo pendiente: " + diferencia.ToString("C2") :
                diferencia < 0 ? " · Importe cobrado de más: " + (-diferencia).ToString("C2") : " · Pagado");
        observaciones.Text = pedido.Observaciones;
        var productos = new ProductoService().Listar().ToDictionary(p => p.IdProducto, p => p.Nombre);
        renglones.DataSource = new DetalleVentaService().ListarPorVenta(id).Select(d => new {
            Producto = productos.ContainsKey(d.IdProducto) ? productos[d.IdProducto] : "#" + d.IdProducto,
            d.Cantidad, d.PrecioUnitario, d.Subtotal
        });
        renglones.DataBind();
    }

    protected void Pedido_Command(object sender, CommandEventArgs e)
    {
        if (int.TryParse(Convert.ToString(e.CommandArgument), out int id))
            Actualizar(id, e.CommandName);
    }

    protected void ConfirmarFaltante_Click(object sender, EventArgs e)
    {
        if (ViewState["PedidoConFaltante"] is int id && ViewState["RevisionConFaltante"] is int revision)
            Actualizar(id, "armar_forzar", revision);
    }

    protected void DescartarFaltante_Click(object sender, EventArgs e)
    {
        LimpiarFaltante();
    }

    private void LimpiarFaltante()
    {
        faltante.Visible = false;
        ViewState.Remove("PedidoConFaltante");
        ViewState.Remove("RevisionConFaltante");
    }

    private void Actualizar(int id, string accion, int? revision = null)
    {
        bool permitido;
        switch (accion)
        {
            case "armar": permitido = SeguridadWeb.PuedeArmarPedidos; break;
            case "armar_forzar": permitido = SeguridadWeb.PuedeArmarConFaltante; break;
            case "pagar": permitido = SeguridadWeb.PuedeCobrarPedidos; break;
            case "entregar": permitido = SeguridadWeb.PuedeEntregarPedidos; break;
            case "entregar_pago": permitido = SeguridadWeb.PuedeEntregarPedidos && SeguridadWeb.PuedeCobrarPedidos; break;
            case "cancelar": permitido = SeguridadWeb.PuedeCancelarPedidosVentas; break;
            default: permitido = false; break;
        }
        if (!permitido)
            throw new HttpException(403, "Tu grupo no tiene permiso para esta acción.");
        LimpiarFaltante();
        mensaje.Visible = false;
        int? revisionInicial = null;
        try
        {
            if (accion == "armar") revisionInicial = servicio.Listar(id).SingleOrDefault()?.Revision;
            servicio.Actualizar(id, SeguridadWeb.UsuarioActual.IdUsuario, accion, revision);
            mensaje.CssClass = "alert alert-success";
            switch (accion)
            {
                case "armar":
                case "armar_forzar": textoMensaje.Text = "Pedido armado. Se actualizó el stock."; break;
                case "pagar": textoMensaje.Text = "Pago registrado."; break;
                case "cancelar": textoMensaje.Text = "Pedido cancelado. Las unidades volvieron al stock."; break;
                case "entregar_pago": textoMensaje.Text = "Se confirmó el envío o el retiro y se registró el pago pendiente."; break;
                default: textoMensaje.Text = "Se confirmó el envío o el retiro."; break;
            }
        }
        catch (System.Data.SqlClient.SqlException ex) when (ex.Number == 50116 && revisionInicial.HasValue && SeguridadWeb.PuedeArmarConFaltante)
        {
            ViewState["PedidoConFaltante"] = id;
            ViewState["RevisionConFaltante"] = revisionInicial.Value;
            textoFaltante.Text = "Pedido #" + id + ". Faltante de stock: " + ex.Message;
            faltante.Visible = true;
            Cargar();
            return;
        }
        catch (System.Data.SqlClient.SqlException ex) when (ex.Number >= 50101 && ex.Number <= 50120)
        {
            mensaje.CssClass = "alert alert-warning";
            textoMensaje.Text = ex.Number == 50116 ? "Hay un faltante de stock. Se necesita autorización para armar este pedido." : ex.Message;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.TraceError("Error al actualizar el pedido: {0}", ex);
            mensaje.CssClass = "alert alert-warning";
            textoMensaje.Text = "No se pudo actualizar el pedido. Volvé a revisar su estado.";
        }
        mensaje.Visible = true;
        Cargar();
    }
</script>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <div class="d-flex justify-content-between align-items-center flex-wrap gap-2 mb-4">
        <h1 class="h3 mb-0">Pedidos</h1>
        <% if (SeguridadWeb.PuedeRegistrarVentas) { %>
            <a class="btn btn-success" href="RegistrarVenta.aspx">Nuevo pedido</a>
        <% } %>
    </div>
    <asp:Panel ID="mensaje" runat="server" Visible="false" role="status"><asp:Literal ID="textoMensaje" runat="server" Mode="Encode" /></asp:Panel>
    <asp:Panel ID="faltante" runat="server" Visible="false" CssClass="alert alert-warning" role="alert">
        <h2 class="h6">Confirmar armado con faltante</h2>
        <p class="mb-2"><asp:Literal ID="textoFaltante" runat="server" Mode="Encode" /></p>
        <p>Si confirmás, se descontarán todas las unidades del pedido y los productos con faltante quedarán con stock negativo.</p>
        <asp:Button runat="server" Text="Sí, armar de todos modos" CssClass="btn btn-warning" OnClick="ConfirmarFaltante_Click" />
        <asp:Button runat="server" Text="Volver a preparación" CssClass="btn btn-outline-secondary" OnClick="DescartarFaltante_Click" />
    </asp:Panel>
    <asp:Panel ID="ficha" runat="server" Visible="false" CssClass="card mb-4">
        <div class="card-body">
            <div class="d-flex justify-content-between gap-2 flex-wrap">
                <h2 class="h5"><asp:Literal ID="titulo" runat="server" Mode="Encode" /></h2>
                <a href="Pedidos.aspx" class="btn btn-sm btn-outline-secondary">Cerrar detalle</a>
            </div>
            <p class="mb-1"><asp:Literal ID="contacto" runat="server" Mode="Encode" /></p>
            <p class="mb-1"><asp:Literal ID="pago" runat="server" Mode="Encode" /></p>
            <p><asp:Literal ID="observaciones" runat="server" Mode="Encode" /></p>
            <div class="table-responsive">
                <asp:GridView ID="renglones" runat="server" AutoGenerateColumns="false" CssClass="table" GridLines="None">
                    <Columns>
                        <asp:BoundField DataField="Producto" HeaderText="Producto" />
                        <asp:BoundField DataField="Cantidad" HeaderText="Cantidad" DataFormatString="{0:0.###}" />
                        <asp:BoundField DataField="PrecioUnitario" HeaderText="Precio unitario" DataFormatString="{0:C2}" />
                        <asp:BoundField DataField="Subtotal" HeaderText="Subtotal" DataFormatString="{0:C2}" />
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </asp:Panel>
    <asp:Repeater ID="grupos" runat="server">
        <ItemTemplate>
            <section class='pedido-columna pedido-columna--<%#: Eval("Tono") %> mb-4'>
                <h2 class="h5 mb-3"><%#: Eval("Nombre") %> (<%#: ((List<PedidoVenta>)Eval("Pedidos")).Count %>)</h2>
                <asp:PlaceHolder runat="server" Visible='<%# ((List<PedidoVenta>)Eval("Pedidos")).Count == 0 %>'>
                    <p class="border rounded text-secondary p-3">Todavía no hay pedidos en esta lista.</p>
                </asp:PlaceHolder>
                <asp:Repeater runat="server" DataSource='<%# Eval("Pedidos") %>'>
                    <ItemTemplate>
                        <article class="card pedido-fila mb-2">
                            <div class="card-body d-flex justify-content-between align-items-center flex-wrap gap-3">
                                <div>
                                    <asp:HyperLink runat="server" CssClass="fw-semibold text-decoration-none"
                                        Visible='<%# SeguridadWeb.PuedeVerDetallePedidosVentas %>' NavigateUrl='<%# Eval("IdVenta", "Pedidos.aspx?id={0}") %>'>
                                        #<%#: Eval("IdVenta") %> · <%#: Eval("Cliente") %></asp:HyperLink>
                                    <asp:PlaceHolder runat="server" Visible='<%# !SeguridadWeb.PuedeVerDetallePedidosVentas %>'>
                                        <strong>#<%#: Eval("IdVenta") %> · <%#: Eval("Cliente") %></strong>
                                    </asp:PlaceHolder>
                                    <div class="text-secondary small">
                                        <%#: (bool)Eval("Envio") ? "Envío" : "Retiro" %> · <%#: Eval("Fecha", "{0:dd/MM/yyyy HH:mm}") %> · <%#: Eval("Total", "{0:C2}") %>
                                        <span class='<%# (bool)Eval("Pagado") ? "estado estado--bien" : "estado estado--alerta" %>'><%#: (bool)Eval("Pagado") ? "Pagado" : "Pendiente de pago" %></span>
                                    </div>
                                </div>
                                <div class="d-flex flex-wrap gap-2">
                                    <asp:LinkButton runat="server" CssClass="btn btn-outline-success btn-sm"
                                        Visible='<%# SeguridadWeb.PuedeCobrarPedidos && !(bool)Eval("Pagado") && (EtapaPedido)Eval("Etapa") != EtapaPedido.Entregado %>'
                                        CommandName="pagar" CommandArgument='<%# Eval("IdVenta") %>' OnCommand="Pedido_Command" Text="Marcar como pagado" />
                                    <asp:HyperLink runat="server" CssClass="btn btn-outline-secondary btn-sm"
                                        Visible='<%# SeguridadWeb.PuedeEditarPedidosVentas && (EtapaPedido)Eval("Etapa") == EtapaPedido.Preparacion %>'
                                        NavigateUrl='<%# Eval("IdVenta", "RegistrarVenta.aspx?editar={0}") %>' Text="Editar pedido" />
                                    <asp:LinkButton runat="server" CssClass="btn btn-success btn-sm"
                                        Visible='<%# SeguridadWeb.PuedeArmarPedidos && (EtapaPedido)Eval("Etapa") == EtapaPedido.Preparacion %>'
                                        CommandName="armar" CommandArgument='<%# Eval("IdVenta") %>' OnCommand="Pedido_Command"
                                        Text="Marcar como armado" />
                                    <asp:LinkButton runat="server" CssClass="btn btn-success btn-sm"
                                        Visible='<%# SeguridadWeb.PuedeEntregarPedidos && ((bool)Eval("Pagado") || SeguridadWeb.PuedeCobrarPedidos) && (EtapaPedido)Eval("Etapa") == EtapaPedido.Armado %>'
                                        CommandName='<%# (bool)Eval("Pagado") ? "entregar" : "entregar_pago" %>'
                                        CommandArgument='<%# Eval("IdVenta") %>' OnCommand="Pedido_Command"
                                        OnClientClick='<%# (bool)Eval("Pagado") ? "" :
                                            "return confirm(\"Este pedido tiene un saldo pendiente. ¿Confirmás la entrega o el retiro y registrás ese saldo como pagado?\");" %>'
                                        Text='<%# (bool)Eval("Envio") ? "Confirmar envío" : "Confirmar retiro" %>' />
                                    <asp:LinkButton runat="server" CssClass="btn btn-outline-danger btn-sm"
                                        Visible='<%# SeguridadWeb.PuedeCancelarPedidosVentas && (EtapaPedido)Eval("Etapa") == EtapaPedido.Armado %>'
                                        CommandName="cancelar" CommandArgument='<%# Eval("IdVenta") %>' OnCommand="Pedido_Command"
                                        OnClientClick='<%# (bool)Eval("Pagado")
                                            ? "return confirm(\"¿Cancelar el pedido y devolver las unidades al stock? El pago registrado se conserva. Gestioná cualquier devolución de dinero por separado.\");"
                                            : "return confirm(\"¿Cancelar el pedido y devolver las unidades al stock?\");" %>'
                                        Text="Cancelar pedido" />
                                </div>
                            </div>
                        </article>
                    </ItemTemplate>
                </asp:Repeater>
            </section>
        </ItemTemplate>
    </asp:Repeater>
</asp:Content>
