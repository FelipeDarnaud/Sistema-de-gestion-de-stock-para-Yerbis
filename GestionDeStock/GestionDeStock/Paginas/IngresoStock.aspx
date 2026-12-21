<%@ Page Language="C#" MasterPageFile="~/Paginas/SiteMaster.master" AutoEventWireup="true" CodeBehind="IngresoStock.aspx.cs" Inherits="GestionDeStock.Paginas.IngresoStock" Culture="es-AR" UICulture="es" %>
<asp:Content ID="Head" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Body" ContentPlaceHolderID="MainContent" runat="server">
<div class="d-flex flex-wrap justify-content-between align-items-center gap-3 mb-4">
<div>
<h1 class="h3 fw-bold mb-1"><asp:Literal ID="litTitulo" runat="server" Mode="Encode" Text="Ingreso de mercadería" /></h1>
<p class="text-secondary mb-0">Registro de compras y actualización de existencias</p>
</div>
<span class="badge text-bg-success p-2">Módulo Stock</span>
</div>
<asp:Panel ID="pnlMensaje" runat="server" Visible="false" role="alert">
<asp:Literal ID="litMensaje" runat="server" Mode="Encode" />
</asp:Panel>
<asp:PlaceHolder ID="phOperacion" runat="server">
<div class="card border-0 shadow-sm mb-4"><div class="card-body">
<asp:Label runat="server" AssociatedControlID="ddlOperacion" Text="Tipo de operación" CssClass="form-label" />
<asp:DropDownList ID="ddlOperacion" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="Operacion_Changed">
<asp:ListItem Value="" Text="Seleccioná el tipo de operación" />
<asp:ListItem Value="ingreso" Text="Ingreso de mercadería (compra)" />
<asp:ListItem Value="sumar" Text="Ajuste de inventario: sumar unidades" />
<asp:ListItem Value="descontar" Text="Ajuste de inventario: descontar unidades" />
</asp:DropDownList>
<p class="text-secondary mt-2 mb-0">Los ajustes requieren un motivo y quedan registrados en Movimientos de stock.</p>
</div></div>
<asp:Panel ID="pnlDatos" runat="server" Visible="false">
    <div class="card border-0 shadow-sm mb-4"><div class="card-body p-4">
        <h2 class="h5 mb-3">Datos de la operación</h2>
        <asp:PlaceHolder ID="phProveedor" runat="server">
            <asp:Panel ID="pnlProveedorElegido" runat="server" Visible="false" CssClass="mb-3">
                <span class="text-secondary d-block">Proveedor</span>
                <strong><asp:Literal ID="litProveedor" runat="server" Mode="Encode" /></strong>
                <asp:Button runat="server" Text="Cambiar" OnClick="CambiarProveedor_Click" CssClass="btn btn-sm btn-outline-secondary ms-2" />
            </asp:Panel>
            <asp:Panel ID="pnlBuscarProveedor" runat="server" CssClass="mb-3" data-catalog-search="true">
                <asp:Label runat="server" AssociatedControlID="txtBuscarProveedor" Text="Buscar proveedor por nombre o CUIT" CssClass="form-label" />
                <asp:TextBox ID="txtBuscarProveedor" runat="server" CssClass="form-control" MaxLength="100" autocomplete="off" />
                <asp:HiddenField ID="proveedorElegido" runat="server" />
                <asp:Button ID="btnProveedor" runat="server" Text="Seleccionar proveedor" OnClick="Proveedor_Click"
                    CssClass="d-none" UseSubmitBehavior="false" data-search-submit="true" />
                <div class="list-group mt-2">
                    <asp:Repeater ID="proveedoresBusqueda" runat="server">
                        <ItemTemplate>
                            <button type="button" class="list-group-item list-group-item-action" data-catalog-id='<%#: Eval("IdProveedor") %>' hidden>
                                <span><%#: Eval("Nombre") %> <%#: Eval("CUIT") %></span>
                            </button>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
                <p class="small text-secondary mt-2 mb-0" data-search-status role="status"></p>
            </asp:Panel>
        </asp:PlaceHolder>
        <div class="mb-3"><span class="text-secondary d-block">Responsable</span><strong><asp:Literal ID="litResponsable" runat="server" Mode="Encode" /></strong></div>
        <asp:Label runat="server" AssociatedControlID="txtObservaciones" Text="Observaciones / motivo del ajuste" CssClass="form-label" />
        <asp:TextBox ID="txtObservaciones" runat="server" CssClass="form-control" MaxLength="500" />
    </div></div>
</asp:Panel>
<asp:Panel ID="pnlCarrito" runat="server" Visible="false">
    <div class="card border-0 shadow-sm mb-4"><div class="card-body p-4">
        <h2 class="h5 mb-3">Agregar mercadería</h2>
        <asp:Panel runat="server" data-catalog-search="true">
            <asp:Label runat="server" AssociatedControlID="txtBuscarProducto" Text="Buscar producto por nombre o código" CssClass="form-label" />
            <asp:TextBox ID="txtBuscarProducto" runat="server" CssClass="form-control" MaxLength="100" autocomplete="off" />
            <asp:HiddenField ID="productoElegido" runat="server" />
            <asp:Button ID="btnAgregar" runat="server" Text="Agregar producto" OnClick="Agregar_Click"
                CssClass="d-none" UseSubmitBehavior="false" data-search-submit="true" />
            <div class="list-group mt-2">
                <asp:Repeater ID="productosBusqueda" runat="server">
                    <ItemTemplate>
                        <button type="button" class="list-group-item list-group-item-action d-flex justify-content-between gap-2"
                            data-catalog-id='<%#: Eval("IdProducto") %>' hidden>
                            <span><%#: Eval("Codigo") %> · <%#: Eval("Nombre") %></span>
                            <span class="small text-secondary text-nowrap">Stock actual: <%#: Eval("StockActual", "{0:0.###}") %></span>
                        </button>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
            <p class="small text-secondary mt-2 mb-0" data-search-status role="status"></p>
        </asp:Panel>
    </div></div>
<div class="card border-0 shadow-sm mb-4">
<div class="card-body p-4">
<h2 class="h5 fw-bold mb-3">Productos seleccionados</h2>
<div class="table-responsive">
<asp:GridView ID="gvCarrito" runat="server" AutoGenerateColumns="false" CssClass="table table-hover align-middle" GridLines="None" EmptyDataText="El carrito está vacío." DataKeyNames="Id" OnRowCommand="Carrito_Command">
<HeaderStyle CssClass="table-light" />
<PagerStyle CssClass="pagination-container" />
<Columns>
<asp:BoundField DataField="Codigo" HeaderText="Código" HtmlEncode="true" />
<asp:BoundField DataField="Nombre" HeaderText="Producto" HtmlEncode="true" />
<asp:TemplateField HeaderText="Cantidad"><ItemTemplate>
    <div class="input-group input-group-sm flex-nowrap" data-cantidad-fila style="min-width: 8rem">
        <button type="button" class="btn btn-outline-secondary" data-paso-cantidad="-1" aria-label="Disminuir cantidad">−</button>
        <asp:TextBox ID="cantidadFila" runat="server" MaxLength="22" CssClass="form-control text-center"
            inputmode="decimal" aria-label="Cantidad" data-cantidad="true" Text='<%# Eval("Cantidad", "{0:0.###}") %>' />
        <button type="button" class="btn btn-outline-secondary" data-paso-cantidad="1" aria-label="Aumentar cantidad">+</button>
    </div>
    <small class="text-secondary text-nowrap">Stock actual: <%#: Eval("StockActual", "{0:0.###}") %></small>
</ItemTemplate></asp:TemplateField>
<asp:TemplateField HeaderText="Costo unitario"><ItemTemplate>
    <asp:TextBox ID="costoFila" runat="server" MaxLength="22" CssClass="form-control form-control-sm"
        inputmode="decimal" aria-label="Costo unitario" data-costo="true" Text='<%# Eval("Costo", "{0:0.00}") %>' />
</ItemTemplate></asp:TemplateField>
<asp:TemplateField HeaderText="Subtotal"><ItemTemplate>
    <span data-subtotal><%#: Eval("Subtotal", "{0:C2}") %></span>
</ItemTemplate></asp:TemplateField>
<asp:TemplateField>
<ItemTemplate>
<asp:LinkButton runat="server" CssClass="btn btn-sm btn-outline-secondary" CommandName="QuitarProducto" CommandArgument='<%# Eval("Id") %>' Text="Quitar" />
</ItemTemplate>
</asp:TemplateField>
</Columns>
</asp:GridView>
</div>
<p class="fw-bold" data-total-carrito aria-live="polite">
<asp:Literal ID="litTotal" runat="server" Mode="Encode" />
</p>
<p class="text-secondary"><asp:Literal ID="litAyudaOperacion" runat="server" Mode="Encode" /></p>
<div class="d-flex flex-wrap gap-2">
<asp:Button ID="btnConfirmar" runat="server" Text="Confirmar operación" OnClick="Confirmar_Click" CssClass="btn btn-success" />
<asp:Button ID="btnVaciar" runat="server" Text="Vaciar selección" OnClick="Vaciar_Click" CssClass="btn btn-outline-secondary"  />
</div>
</div>
</div>
</asp:Panel>
</asp:PlaceHolder>
<script src="<%= ResolveUrl("~/Scripts/SelectorCarrito.js") %>"></script>
</asp:Content>
