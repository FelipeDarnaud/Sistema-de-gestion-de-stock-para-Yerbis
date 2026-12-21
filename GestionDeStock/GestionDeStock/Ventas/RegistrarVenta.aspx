<%@ Page Language="C#" MasterPageFile="~/Paginas/SiteMaster.master" AutoEventWireup="true" CodeBehind="RegistrarVenta.aspx.cs" Inherits="GestionDeStock.Ventas.RegistrarVenta" Culture="es-AR" UICulture="es" %>
<asp:Content ID="Head" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Body" ContentPlaceHolderID="MainContent" runat="server">
<div class="d-flex flex-wrap justify-content-between align-items-center gap-3 mb-4">
<div>
<h1 class="h3 fw-bold mb-1"><asp:Literal ID="tituloVenta" runat="server" Mode="Encode" Text="Registrar venta" /></h1>
<p class="text-secondary mb-0">Selección de productos, cliente y forma de pago</p>
</div>
<span class="badge text-bg-success p-2">Módulo Ventas</span>
</div>
<asp:Panel ID="pnlMensaje" runat="server" Visible="false" role="alert">
<asp:Literal ID="litMensaje" runat="server" Mode="Encode" />
</asp:Panel>
<asp:Panel ID="pnlClienteElegido" runat="server" Visible="false" CssClass="card border-0 shadow-sm mb-3">
    <div class="card-body">
        <h2 class="h6 text-secondary mb-1">Cliente</h2>
        <p class="h5 mb-2"><asp:Literal ID="litClienteSeleccionado" runat="server" Mode="Encode" /></p>
        <asp:Button ID="btnCambiarCliente" runat="server" Text="Cambiar" CssClass="btn btn-sm btn-outline-secondary" OnClick="CambiarCliente_Click" />
        <asp:Panel ID="pnlDeuda" runat="server" Visible="false" CssClass="alert alert-warning mt-3 mb-0" role="alert">
            <asp:Literal ID="litDeuda" runat="server" Mode="Encode" />
        </asp:Panel>
    </div>
</asp:Panel>
<asp:Panel ID="pnlSeleccionCliente" runat="server" CssClass="card border-0 shadow-sm mb-4">
    <div class="card-body p-4">
        <h2 class="h5 mb-3">Elegí o agregá un cliente</h2>
    <div data-buscar-clientes="<%= ResolveUrl("~/Ventas/BuscarClientes.aspx") %>">
        <asp:Label runat="server" AssociatedControlID="txtBuscarCliente" CssClass="form-label" Text="Buscar cliente por nombre, apellido o documento" />
        <asp:TextBox ID="txtBuscarCliente" runat="server" CssClass="form-control" MaxLength="200" autocomplete="off" />
        <asp:HiddenField ID="clienteElegido" runat="server" />
        <asp:Button ID="btnSeleccionarCliente" runat="server" CssClass="d-none" Text="Seleccionar cliente"
            OnClick="SeleccionarCliente_Click" UseSubmitBehavior="false" data-seleccionar-cliente="true" />
        <p class="text-secondary small mt-2" data-clientes-aviso role="status"></p>
        <div class="list-group mb-3" data-clientes-resultados aria-label="Clientes que coinciden"></div>
    </div>
    <asp:Button ID="btnNuevoCliente" runat="server" CssClass="btn btn-outline-success" Text="Nuevo cliente" OnClick="NuevoCliente_Click" />
    <asp:Panel ID="pnlNuevoCliente" runat="server" Visible="false" CssClass="border rounded p-3 mt-3" DefaultButton="btnGuardarCliente">
        <h3 class="h6">Datos del nuevo cliente</h3>
        <div class="row g-3">
<div class="col-12 col-md-6">
    <asp:Label runat="server" AssociatedControlID="txtClienteNombre" CssClass="form-label" Text="Nombre (obligatorio)" />
    <asp:TextBox ID="txtClienteNombre" runat="server" CssClass="form-control" MaxLength="100" />
</div>
<div class="col-12 col-md-6">
    <asp:Label runat="server" AssociatedControlID="txtClienteApellido" CssClass="form-label" Text="Apellido" />
    <asp:TextBox ID="txtClienteApellido" runat="server" CssClass="form-control" MaxLength="100" />
</div>
<div class="col-12 col-md-6">
    <asp:Label runat="server" AssociatedControlID="txtClienteDocumento" CssClass="form-label" Text="Documento" />
    <asp:TextBox ID="txtClienteDocumento" runat="server" CssClass="form-control" MaxLength="30" />
</div>
<div class="col-12 col-md-6">
    <asp:Label runat="server" AssociatedControlID="txtClienteTelefono" CssClass="form-label" Text="Teléfono" />
    <asp:TextBox ID="txtClienteTelefono" runat="server" CssClass="form-control" MaxLength="40" />
</div>
<div class="col-12 col-md-6">
    <asp:Label runat="server" AssociatedControlID="txtClienteEmail" CssClass="form-label" Text="Correo electrónico" />
    <asp:TextBox ID="txtClienteEmail" runat="server" CssClass="form-control" MaxLength="254" />
</div>
        </div>
        <div class="mt-3 d-flex gap-2">
            <asp:Button ID="btnGuardarCliente" runat="server" CssClass="btn btn-success" Text="Guardar y seleccionar" OnClick="GuardarCliente_Click" />
            <asp:Button ID="btnCancelarCliente" runat="server" CssClass="btn btn-outline-secondary" Text="Cancelar alta" OnClick="CancelarCliente_Click" />
        </div>
    </asp:Panel>
    </div>
</asp:Panel>
<asp:HyperLink ID="lnkVenta" runat="server" Visible="false" CssClass="btn btn-outline-success mb-3" Text="Ver pedido guardado" />
<asp:Panel ID="pnlOperacion" runat="server" Visible="false" data-carrito="venta">
    <div class="row g-3">
        <div class="col-12 col-xl-8">
<div class="card border-0 shadow-sm mb-4">
<div class="card-body p-4">
<h2 class="h5 fw-bold mb-3">Productos de la venta</h2>
<asp:Panel runat="server" CssClass="mb-2" data-catalog-search="true">
    <asp:Label runat="server" AssociatedControlID="txtBuscarProducto" CssClass="form-label" Text="Buscar por nombre o código" />
    <asp:TextBox ID="txtBuscarProducto" runat="server" CssClass="form-control" MaxLength="100" autocomplete="off" />
    <asp:HiddenField ID="productoElegido" runat="server" />
    <asp:Button ID="btnAgregar" runat="server" Text="Agregar producto" OnClick="Agregar_Click" data-search-submit="true"
        CssClass="d-none" UseSubmitBehavior="false" />
    <div class="list-group mt-2" aria-label="Productos que coinciden">
        <asp:Repeater ID="productosBusqueda" runat="server">
            <ItemTemplate>
                <button type="button" class="list-group-item list-group-item-action d-flex justify-content-between gap-2"
                    data-catalog-id='<%#: Eval("IdProducto") %>' hidden>
                    <span><%#: Eval("Codigo") %> · <%#: Eval("Nombre") %> · <%#: Eval("PrecioVentaActual", "{0:C2}") %></span>
                    <span class="text-nowrap small text-secondary">Stock actual: <%#: Eval("StockActual", "{0:0.###}") %></span>
                </button>
            </ItemTemplate>
        </asp:Repeater>
    </div>
    <p class="small text-secondary mt-2 mb-0" data-search-status role="status"></p>
</asp:Panel>
</div>
</div>
<div class="card border-0 shadow-sm mb-4">
<div class="card-body p-4">
<h2 class="h5 fw-bold mb-3">Carrito</h2>
<div class="table-responsive">
<asp:GridView ID="gvCarrito" runat="server" AutoGenerateColumns="false" CssClass="table table-hover align-middle" GridLines="None" EmptyDataText="El carrito está vacío." DataKeyNames="Id" OnRowCommand="Carrito_Command">
<HeaderStyle CssClass="table-light" />
<PagerStyle CssClass="pagination-container" />
<Columns>
<asp:BoundField DataField="Codigo" HeaderText="Código" HtmlEncode="true" />
<asp:BoundField DataField="Nombre" HeaderText="Producto" HtmlEncode="true" />
<asp:BoundField DataField="Precio" HeaderText="Precio unitario" HtmlEncode="true" DataFormatString="{0:C2}" />
<asp:TemplateField HeaderText="Cantidad">
    <ItemTemplate>
        <div class="input-group input-group-sm flex-nowrap" data-cantidad-fila style="min-width: 8rem">
            <button type="button" class="btn btn-outline-secondary" data-paso-cantidad="-1" aria-label="Disminuir cantidad">−</button>
            <asp:TextBox ID="txtCantidadFila" runat="server" MaxLength="22" CssClass="form-control form-control-sm text-center"
                inputmode="decimal" aria-label="Cantidad" data-cantidad="true" Text='<%# Eval("Cantidad", "{0:0.###}") %>' />
            <button type="button" class="btn btn-outline-secondary" data-paso-cantidad="1" aria-label="Aumentar cantidad">+</button>
        </div>
        <small class="d-block text-secondary mt-1 text-nowrap">Stock actual: <%#: Eval("StockActual", "{0:0.###}") %></small>
    </ItemTemplate>
</asp:TemplateField>
<asp:TemplateField HeaderText="Subtotal"><ItemTemplate>
    <span data-subtotal data-precio='<%#: Convert.ToDecimal(Eval("Precio")).ToString(System.Globalization.CultureInfo.InvariantCulture) %>'><%#: Eval("Subtotal", "{0:C2}") %></span>
</ItemTemplate></asp:TemplateField>
<asp:TemplateField>
<ItemTemplate>
<asp:LinkButton runat="server" CssClass="btn btn-sm btn-outline-secondary" CommandName="QuitarProducto" CommandArgument='<%# Eval("Id") %>' Text="Quitar" />
</ItemTemplate>
</asp:TemplateField>
</Columns>
</asp:GridView>
</div>
<div class="d-flex flex-wrap gap-2">
<asp:Button ID="btnActualizar" runat="server" Text="Actualizar precios" OnClick="Actualizar_Click" CssClass="btn btn-outline-secondary"  />
<asp:Button ID="btnVaciar" runat="server" Text="Vaciar carrito" OnClick="Vaciar_Click" CssClass="btn btn-outline-secondary"  />
</div>
</div>
</div>

        </div>
        <div class="col-12 col-xl-4">
            <div class="card border-0 shadow-sm">
                <div class="card-body">
                    <h2 class="h5">Pago y entrega</h2>
                    <div class="mb-3">
                        <asp:Label runat="server" AssociatedControlID="ddlPago" Text="Forma de pago" CssClass="form-label" />
                        <asp:DropDownList ID="ddlPago" runat="server" CssClass="form-select" />
                    </div>
                    <div class="mb-3">
                        <asp:Label runat="server" AssociatedControlID="txtFecha" Text="Fecha de la venta" CssClass="form-label" />
                        <asp:TextBox ID="txtFecha" runat="server" TextMode="Date" CssClass="form-control" />
                    </div>
                    <div class="mb-3">
                        <asp:Label runat="server" AssociatedControlID="ddlEntrega" Text="Tipo de entrega" CssClass="form-label" />
                        <asp:DropDownList ID="ddlEntrega" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="Entrega_Changed">
                            <asp:ListItem Value="envio">Envío</asp:ListItem>
                            <asp:ListItem Value="retiro">Retiro</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <asp:Panel ID="pnlEnvio" runat="server">
                        <div class="mb-3">
                            <asp:Label runat="server" AssociatedControlID="ddlLocalidad" Text="Localidad" CssClass="form-label" />
                            <asp:DropDownList ID="ddlLocalidad" runat="server" CssClass="form-select" />
                        </div>
                        <div class="mb-3">
                            <asp:Label runat="server" AssociatedControlID="txtDireccion" Text="Dirección" CssClass="form-label" />
                            <asp:TextBox ID="txtDireccion" runat="server" CssClass="form-control" MaxLength="200" />
                        </div>
                        <div class="mb-3">
                            <asp:Label runat="server" AssociatedControlID="txtHorario" Text="Horarios de recepción" CssClass="form-label" />
                            <asp:TextBox ID="txtHorario" runat="server" CssClass="form-control" MaxLength="120" />
                        </div>
                    </asp:Panel>
                    <div class="mb-3">
                        <asp:Label runat="server" AssociatedControlID="txtTelefonoPedido" Text="Teléfono" CssClass="form-label" />
                        <asp:TextBox ID="txtTelefonoPedido" runat="server" TextMode="Phone" CssClass="form-control" MaxLength="40" />
                    </div>
                    <div class="mb-3">
                        <asp:CheckBox ID="chkPagado" runat="server" Text=" Pagado" />
                        <asp:Panel ID="pnlCobroPrevio" runat="server" Visible="false" CssClass="small text-secondary mt-1">
                            <span data-cobro-previo><asp:Literal ID="litCobroPrevio" runat="server" Mode="Encode" /></span>
                        </asp:Panel>
                    </div>
                    <div class="mb-3">
                        <asp:Label runat="server" AssociatedControlID="txtDescuento" Text="Descuento (%)" CssClass="form-label" />
                        <asp:TextBox ID="txtDescuento" runat="server" data-descuento="true" CssClass="form-control" MaxLength="6" Text="0" />
                    </div>
                    <div class="mb-3">
                        <asp:Label runat="server" AssociatedControlID="txtObservaciones" Text="Observaciones" CssClass="form-label" />
                        <asp:TextBox ID="txtObservaciones" runat="server" CssClass="form-control" MaxLength="500" />
                    </div>
                    <div class="border-top mt-3 pt-3">
                        <h2 class="h5">Cuenta del pedido</h2>
                        <p class="fw-semibold" data-total-carrito aria-live="polite"><asp:Literal ID="litResumen" runat="server" Mode="Encode" /></p>
                        <p class="small text-secondary">El stock se descuenta al marcar el pedido como armado.</p>
                        <asp:Button ID="btnConfirmar" runat="server" Text="Guardar pedido" OnClick="Confirmar_Click" CssClass="btn btn-success w-100" />
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Panel>
<script src="<%= ResolveUrl("~/Scripts/SelectorCarrito.js") %>"></script>
<script src="<%= ((GestionDeStock.SiteMaster)Master).RecursoVersionado("~/Scripts/BusquedaClientes.js") %>"></script>
</asp:Content>
