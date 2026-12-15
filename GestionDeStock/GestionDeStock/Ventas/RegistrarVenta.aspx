<%@ Page Language="C#" MasterPageFile="~/Paginas/SiteMaster.master" AutoEventWireup="true" CodeBehind="RegistrarVenta.aspx.cs" Inherits="GestionDeStock.Ventas.RegistrarVenta" Culture="es-AR" UICulture="es" %>
<asp:Content ID="Head" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Body" ContentPlaceHolderID="MainContent" runat="server">
<div class="d-flex flex-wrap justify-content-between align-items-center gap-3 mb-4">
<div>
<h1 class="h3 fw-bold mb-1">Registrar venta</h1>
<p class="text-secondary mb-0">Selección de productos, cliente y forma de pago</p>
</div>
<span class="badge text-bg-success p-2">Módulo Ventas</span>
</div>
<asp:Panel ID="pnlMensaje" runat="server" Visible="false" role="alert">
<asp:Literal ID="litMensaje" runat="server" Mode="Encode" />
</asp:Panel>
<div class="card border-0 shadow-sm mb-4">
<div class="card-body p-4">
<h2 class="h5 fw-bold mb-3">Productos de la venta</h2>
<div class="row g-3">
<div class="col-12 col-md-6">
<asp:Label runat="server" AssociatedControlID="ddlProducto" CssClass="form-label" Text="Producto disponible" />
<asp:DropDownList ID="ddlProducto" runat="server" CssClass="form-select">
</asp:DropDownList>
</div>
<div class="col-12 col-md-6">
<asp:Label runat="server" AssociatedControlID="txtCantidad" CssClass="form-label" Text="Cantidad (hasta 3 decimales)" />
<asp:TextBox ID="txtCantidad" runat="server" CssClass="form-control" MaxLength="30" Text="1" />
</div>
</div>
<div class="mt-3">
<asp:Button ID="btnAgregar" runat="server" Text="Agregar / actualizar cantidad" OnClick="Agregar_Click" CssClass="btn btn-success"  />
</div>
<p class="text-secondary mt-2 mb-0">Para cambiar una cantidad, seleccioná el producto y volvé a agregarlo con la cantidad deseada.</p>
</div>
</div>
<div class="card border-0 shadow-sm mb-4">
<div class="card-body p-4">
<h2 class="h5 fw-bold mb-3">Carrito</h2>
<div class="table-responsive">
<asp:GridView ID="gvCarrito" runat="server" AutoGenerateColumns="false" CssClass="table table-hover align-middle" GridLines="None" EmptyDataText="No hay registros para mostrar." OnRowCommand="Carrito_Command">
<HeaderStyle CssClass="table-light" />
<PagerStyle CssClass="pagination-container" />
<Columns>
<asp:BoundField DataField="Codigo" HeaderText="Código" HtmlEncode="true" />
<asp:BoundField DataField="Nombre" HeaderText="Producto" HtmlEncode="true" />
<asp:BoundField DataField="Precio" HeaderText="Precio unitario" HtmlEncode="true" DataFormatString="{0:C2}" />
<asp:BoundField DataField="Cantidad" HeaderText="Cantidad" HtmlEncode="true" DataFormatString="{0:#,##0.###}" />
<asp:BoundField DataField="Subtotal" HeaderText="Subtotal" HtmlEncode="true" DataFormatString="{0:C2}" />
<asp:TemplateField>
<ItemTemplate>
<asp:LinkButton runat="server" CssClass="btn btn-sm btn-outline-secondary" CommandName="QuitarProducto" CommandArgument='<%# Eval("Id") %>' Text="Quitar" />
</ItemTemplate>
</asp:TemplateField>
</Columns>
</asp:GridView>
</div>
<div class="d-flex gap-2">
<asp:Button ID="btnActualizar" runat="server" Text="Actualizar precios" OnClick="Actualizar_Click" CssClass="btn btn-outline-secondary"  />
<asp:Button ID="btnVaciar" runat="server" Text="Vaciar carrito" OnClick="Vaciar_Click" CssClass="btn btn-outline-secondary"  />
</div>
</div>
</div>
<div class="card border-0 shadow-sm mb-4">
<div class="card-body p-4">
<h2 class="h5 fw-bold mb-3">Datos y resumen de la venta</h2>
<div class="row g-3">
<div class="col-12">
    <p class="fw-semibold mb-2"><asp:Literal ID="litClienteSeleccionado" runat="server" Mode="Encode" Text="Seleccioná un cliente para la venta." /></p>
    <asp:Panel runat="server" DefaultButton="btnBuscarCliente">
        <asp:Label runat="server" AssociatedControlID="txtBuscarCliente" CssClass="form-label" Text="Buscar cliente por nombre, apellido o documento" />
        <div class="input-group">
            <asp:TextBox ID="txtBuscarCliente" runat="server" CssClass="form-control" MaxLength="200" />
            <asp:Button ID="btnBuscarCliente" runat="server" CssClass="btn btn-outline-secondary" Text="Buscar" OnClick="BuscarCliente_Click" />
        </div>
    </asp:Panel>
    <p class="text-secondary small mt-2"><asp:Literal ID="litResultadosClientes" runat="server" Mode="Encode" /></p>
    <div class="table-responsive">
        <asp:GridView ID="gvClientes" runat="server" AutoGenerateColumns="false" GridLines="None"
            CssClass="table table-hover align-middle" OnRowCommand="Clientes_Command">
            <Columns>
                <asp:BoundField DataField="Nombre" HeaderText="Cliente" />
                <asp:BoundField DataField="Documento" HeaderText="Documento" />
                <asp:TemplateField>
                    <ItemTemplate>
                        <asp:LinkButton runat="server" Text="Seleccionar" CssClass="btn btn-sm btn-outline-success"
                            CommandName="SeleccionarCliente" CommandArgument='<%# Eval("IdCliente") %>' />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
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
<div class="col-12 col-md-6"><strong>Responsable</strong><div><%= Server.HtmlEncode(GestionDeStock.SeguridadWeb.UsuarioActual.NombreUsuario) %></div></div>
<div class="col-12 col-md-6">
<asp:Label runat="server" AssociatedControlID="ddlPago" CssClass="form-label" Text="Forma de pago" />
<asp:DropDownList ID="ddlPago" runat="server" CssClass="form-select">
</asp:DropDownList>
</div>
<div class="col-12 col-md-6">
<asp:Label runat="server" AssociatedControlID="txtDescuento" CssClass="form-label" Text="Descuento (%)" />
<asp:TextBox ID="txtDescuento" runat="server" CssClass="form-control" MaxLength="6" Text="0" />
</div>
<div class="col-12 col-md-6">
<asp:Label runat="server" AssociatedControlID="txtObservaciones" CssClass="form-label" Text="Observaciones" />
<asp:TextBox ID="txtObservaciones" runat="server" CssClass="form-control" MaxLength="500" Text="" />
</div>
</div>
<div class="mt-3">
<asp:Button ID="btnCalcular" runat="server" Text="Recalcular total" OnClick="Calcular_Click" CssClass="btn btn-outline-secondary"  />
</div>
<p class="fw-bold mt-3">
<asp:Literal ID="litResumen" runat="server" Mode="Encode" />
</p>
<p class="text-secondary">Se registra un pago por el total de la venta. Si el total es cero, no se genera un pago. La confirmación descuenta stock y queda en el historial.</p>
<asp:Button ID="btnConfirmar" runat="server" Text="Confirmar venta" OnClick="Confirmar_Click" CssClass="btn btn-success" OnClientClick="return confirm('¿Confirmar esta venta y descontar el stock?');" />
<asp:HyperLink ID="lnkVenta" runat="server" Visible="false" CssClass="btn btn-outline-success ms-2" Text="Ver venta registrada" />
</div>
</div>
</asp:Content>