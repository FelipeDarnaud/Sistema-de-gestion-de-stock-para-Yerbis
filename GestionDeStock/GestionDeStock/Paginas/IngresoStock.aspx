<%@ Page Language="C#" MasterPageFile="~/Paginas/SiteMaster.master" AutoEventWireup="true" CodeBehind="IngresoStock.aspx.cs" Inherits="GestionDeStock.Paginas.IngresoStock" Culture="es-AR" UICulture="es" %>
<asp:Content ID="Head" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Body" ContentPlaceHolderID="MainContent" runat="server">
<div class="d-flex flex-wrap justify-content-between align-items-center gap-3 mb-4">
<div>
<h1 class="h3 fw-bold mb-1">Ingreso de mercadería</h1>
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
<asp:ListItem Value="ingreso" Text="Ingreso de mercadería (compra)" />
<asp:ListItem Value="sumar" Text="Ajuste de inventario: sumar unidades" />
<asp:ListItem Value="descontar" Text="Ajuste de inventario: descontar unidades" />
</asp:DropDownList>
<p class="text-secondary mt-2 mb-0">Los ajustes requieren un motivo y quedan registrados en Movimientos de stock.</p>
</div></div>
<div class="card border-0 shadow-sm mb-4">
<div class="card-body p-4">
<h2 class="h5 fw-bold mb-3">Datos del ingreso</h2>
<div class="row g-3">
<asp:PlaceHolder ID="phProveedor" runat="server"><div class="col-12 col-md-6">
<asp:Label runat="server" AssociatedControlID="ddlProveedor" CssClass="form-label" Text="Proveedor activo" />
<asp:DropDownList ID="ddlProveedor" runat="server" CssClass="form-select">
</asp:DropDownList>
</div></asp:PlaceHolder>
<div class="col-12 col-md-6"><strong>Responsable</strong><div><%= Server.HtmlEncode(GestionDeStock.SeguridadWeb.UsuarioActual.NombreUsuario) %></div></div>
<asp:PlaceHolder ID="phComprobante" runat="server"><div class="col-12 col-md-6">
<asp:Label runat="server" AssociatedControlID="txtComprobante" CssClass="form-label" Text="Número de comprobante" />
<asp:TextBox ID="txtComprobante" runat="server" CssClass="form-control" MaxLength="80" Text="" />
</div></asp:PlaceHolder>
<div class="col-12 col-md-6">
<asp:Label runat="server" AssociatedControlID="txtObservaciones" CssClass="form-label" Text="Observaciones / motivo del ajuste" />
<asp:TextBox ID="txtObservaciones" runat="server" CssClass="form-control" MaxLength="500" Text="" />
</div>
</div>
</div>
</div>
<div class="card border-0 shadow-sm mb-4">
<div class="card-body p-4">
<h2 class="h5 fw-bold mb-3">Agregar mercadería</h2>
<div class="row g-3">
<div class="col-12 col-md-6">
<asp:Label runat="server" AssociatedControlID="ddlProducto" CssClass="form-label" Text="Producto activo" />
<asp:DropDownList ID="ddlProducto" runat="server" CssClass="form-select">
</asp:DropDownList>
</div>
<div class="col-12 col-md-6">
<asp:Label runat="server" AssociatedControlID="txtCantidad" CssClass="form-label" Text="Cantidad (hasta 3 decimales)" />
<asp:TextBox ID="txtCantidad" runat="server" CssClass="form-control" MaxLength="30" Text="1" />
</div>
<asp:PlaceHolder ID="phCosto" runat="server"><div class="col-12 col-md-6">
<asp:Label runat="server" AssociatedControlID="txtCosto" CssClass="form-label" Text="Costo unitario (hasta 2 decimales)" />
<asp:TextBox ID="txtCosto" runat="server" CssClass="form-control" MaxLength="30" Text="0" />
</div></asp:PlaceHolder>
</div>
<div class="mt-3">
<asp:Button ID="btnAgregar" runat="server" Text="Agregar producto" OnClick="Agregar_Click" CssClass="btn btn-success"  />
</div>
</div>
</div>
<div class="card border-0 shadow-sm mb-4">
<div class="card-body p-4">
<h2 class="h5 fw-bold mb-3">Productos seleccionados</h2>
<div class="table-responsive">
<asp:GridView ID="gvCarrito" runat="server" AutoGenerateColumns="false" CssClass="table table-hover align-middle" GridLines="None" EmptyDataText="No hay registros para mostrar." OnRowCommand="Carrito_Command">
<HeaderStyle CssClass="table-light" />
<PagerStyle CssClass="pagination-container" />
<Columns>
<asp:BoundField DataField="Codigo" HeaderText="Código" HtmlEncode="true" />
<asp:BoundField DataField="Nombre" HeaderText="Producto" HtmlEncode="true" />
<asp:BoundField DataField="Cantidad" HeaderText="Cantidad" HtmlEncode="true" DataFormatString="{0:#,##0.###}" />
<asp:BoundField DataField="Costo" HeaderText="Costo unitario" HtmlEncode="true" DataFormatString="{0:C2}" />
<asp:BoundField DataField="Subtotal" HeaderText="Subtotal" HtmlEncode="true" DataFormatString="{0:C2}" />
<asp:TemplateField>
<ItemTemplate>
<asp:LinkButton runat="server" CssClass="btn btn-sm btn-outline-secondary" CommandName="QuitarProducto" CommandArgument='<%# Eval("Id") %>' Text="Quitar" />
</ItemTemplate>
</asp:TemplateField>
</Columns>
</asp:GridView>
</div>
<p class="fw-bold">
<asp:Literal ID="litTotal" runat="server" Mode="Encode" />
</p>
<p class="text-secondary">Al confirmar se actualiza el stock según la operación elegida y se registra el movimiento. Los ajustes no generan una compra.</p>
<div class="d-flex flex-wrap gap-2">
<asp:Button ID="btnConfirmar" runat="server" Text="Confirmar operación" OnClick="Confirmar_Click" CssClass="btn btn-success" OnClientClick="return confirm('¿Confirmar esta operación y actualizar el stock?');" />
<asp:Button ID="btnVaciar" runat="server" Text="Vaciar selección" OnClick="Vaciar_Click" CssClass="btn btn-outline-secondary"  />
</div>
</div>
</div>
</asp:PlaceHolder>
<div class="card border-0 shadow-sm mb-4">
<div class="card-body p-4">
<h2 class="h5 fw-bold mb-3">Ingresos registrados</h2><p><a href="Movimientos.aspx">Ver historial de movimientos y ajustes</a></p>
<div class="table-responsive">
<asp:GridView ID="gvIngresos" runat="server" AutoGenerateColumns="false" CssClass="table table-hover align-middle" GridLines="None" EmptyDataText="No hay registros para mostrar." OnRowCommand="Ingresos_Command" AllowPaging="true" PageSize="15" OnPageIndexChanging="gvIngresos_PageIndexChanging">
<HeaderStyle CssClass="table-light" />
<PagerStyle CssClass="pagination-container" />
<Columns>
<asp:BoundField DataField="Id" HeaderText="N.º" HtmlEncode="true" />
<asp:BoundField DataField="Fecha" HeaderText="Fecha" HtmlEncode="true" DataFormatString="{0:dd/MM/yyyy HH:mm}" />
<asp:BoundField DataField="Proveedor" HeaderText="Proveedor" HtmlEncode="true" />
<asp:BoundField DataField="Comprobante" HeaderText="Comprobante" HtmlEncode="true" />
<asp:BoundField DataField="Estado" HeaderText="Estado" HtmlEncode="true" />
<asp:BoundField DataField="IdMovimiento" HeaderText="Movimiento" HtmlEncode="true" />
<asp:TemplateField>
<ItemTemplate>
<asp:LinkButton runat="server" CssClass="btn btn-sm btn-outline-secondary" CommandName="VerIngreso" CommandArgument='<%# Eval("Id") %>' Text="Ver detalle" />
</ItemTemplate>
</asp:TemplateField>
<asp:TemplateField>
<ItemTemplate>
<asp:LinkButton runat="server" CssClass="btn btn-sm btn-outline-secondary" CommandName="ConfirmarPendiente" CommandArgument='<%# Eval("Id") %>' Text="Confirmar" Visible='<%# GestionDeStock.SeguridadWeb.PuedeConfirmarIngresosPendientes && (string)Eval("Estado") == "Pendiente" %>' OnClientClick="return confirm('¿Confirmar este ingreso pendiente y actualizar el stock?');" />
</ItemTemplate>
</asp:TemplateField>
</Columns>
</asp:GridView>
</div>
</div>
</div>
<asp:Panel ID="pnlDetalle" runat="server" Visible="false">
<div class="card border-0 shadow-sm mb-4">
<div class="card-body p-4">
<h2 class="h5">
<asp:Literal ID="litDetalle" runat="server" Mode="Encode" />
</h2>
<p>
<asp:Literal ID="litObservacionesDetalle" runat="server" Mode="Encode" />
</p>
<p class="fw-bold">Costo total del ingreso: <asp:Literal ID="litCostoTotalDetalle" runat="server" Mode="Encode" /></p>
<div class="table-responsive">
<asp:GridView ID="gvDetalleIngreso" runat="server" AutoGenerateColumns="false" CssClass="table table-hover align-middle" GridLines="None" EmptyDataText="No hay registros para mostrar.">
<HeaderStyle CssClass="table-light" />
<PagerStyle CssClass="pagination-container" />
<Columns>
<asp:BoundField DataField="Codigo" HeaderText="Código" HtmlEncode="true" />
<asp:BoundField DataField="Nombre" HeaderText="Producto" HtmlEncode="true" />
<asp:BoundField DataField="Cantidad" HeaderText="Cantidad" HtmlEncode="true" DataFormatString="{0:#,##0.###}" />
<asp:BoundField DataField="CostoUnitario" HeaderText="Costo unitario" HtmlEncode="true" DataFormatString="{0:C2}" />
<asp:BoundField DataField="Subtotal" HeaderText="Subtotal" HtmlEncode="true" DataFormatString="{0:C2}" />
</Columns>
</asp:GridView>
</div>
</div>
</div>
</asp:Panel>
</asp:Content>
