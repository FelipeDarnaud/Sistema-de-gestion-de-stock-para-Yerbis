<%@ Page Language="C#" MasterPageFile="~/Paginas/SiteMaster.master" AutoEventWireup="true" CodeBehind="Proveedores.aspx.cs" Inherits="GestionDeStock.Paginas.Proveedores" Culture="es-AR" UICulture="es" %>
<asp:Content ID="Head" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Body" ContentPlaceHolderID="MainContent" runat="server">
<div class="d-flex flex-wrap justify-content-between align-items-center gap-3 mb-4">
<div>
<h1 class="h3 fw-bold mb-1">Proveedores</h1>
<p class="text-secondary mb-0">Datos de contacto e ingresos de mercadería registrados</p>
</div>
<span class="badge text-bg-success p-2">Módulo Stock</span>
</div>
<asp:Panel ID="pnlMensaje" runat="server" Visible="false" role="alert">
<asp:Literal ID="litMensaje" runat="server" Mode="Encode" />
</asp:Panel>
<div class="row g-3 mb-4">
<div class="col-12 col-md-4">
<div class="card border-0 shadow-sm mb-4">
<div class="card-body p-4">
<div class="text-secondary mb-2">Proveedores registrados</div>
<div class="h2 fw-bold mb-0">
<asp:Literal ID="litTotal" runat="server" Text="—" />
</div>
</div>
</div>
</div>
<div class="col-12 col-md-4">
<div class="card border-0 shadow-sm mb-4">
<div class="card-body p-4">
<div class="text-secondary mb-2">Proveedores activos</div>
<div class="h2 fw-bold mb-0">
<asp:Literal ID="litActivos" runat="server" Text="—" />
</div>
</div>
</div>
</div>
<div class="col-12 col-md-4">
<div class="card border-0 shadow-sm mb-4">
<div class="card-body p-4">
<div class="text-secondary mb-2">Ingresos confirmados</div>
<div class="h2 fw-bold mb-0">
<asp:Literal ID="litCompras" runat="server" Text="—" />
</div>
</div>
</div>
</div>
</div>
<div class="card border-0 shadow-sm mb-4">
<div class="card-body p-4">
<h2 class="h5 fw-bold mb-3">Listado de proveedores</h2>
<asp:Panel runat="server" CssClass="lista-herramientas" DefaultButton="btnBuscar" data-filtro-automatico="true">
<div class="lista-campo">
<asp:Label runat="server" AssociatedControlID="txtBuscar" CssClass="form-label" Text="Nombre, CUIT o teléfono" />
<asp:TextBox ID="txtBuscar" runat="server" CssClass="form-control form-control-sm" MaxLength="150" Text="" />
</div>
<div class="lista-campo">
<asp:Label runat="server" AssociatedControlID="ddlFiltroEstado" CssClass="form-label" Text="Estado" />
<asp:DropDownList ID="ddlFiltroEstado" runat="server" CssClass="form-select form-select-sm">
<asp:ListItem Value="" Text="Todos" />
<asp:ListItem Value="activo" Text="Activos" />
<asp:ListItem Value="inactivo" Text="Inactivos" />
</asp:DropDownList>
</div>
<div class="lista-acciones">
<asp:Button ID="btnBuscar" runat="server" data-aplicar-filtro="true" Text="Buscar" OnClick="Buscar_Click" CssClass="btn btn-sm btn-success"  />
<asp:Button ID="btnLimpiar" runat="server" Text="Limpiar" OnClick="Limpiar_Click" CssClass="btn btn-sm btn-outline-secondary"  />
</div>
</asp:Panel>
<asp:Button ID="btnNuevo" runat="server" Text="Nuevo proveedor" OnClick="Nuevo_Click" CssClass="btn btn-success"  />
<div class="table-responsive">
<asp:GridView ID="gvProveedores" runat="server" AutoGenerateColumns="false" CssClass="table table-hover align-middle" GridLines="None" EmptyDataText="No hay registros para mostrar." OnRowCommand="Proveedores_Command" AllowPaging="true" PageSize="15" OnPageIndexChanging="gvProveedores_PageIndexChanging">
<HeaderStyle CssClass="table-light" />
<PagerStyle CssClass="pagination-container" />
<Columns>
<asp:BoundField DataField="Nombre" HeaderText="Proveedor" HtmlEncode="true" />
<asp:BoundField DataField="CUIT" HeaderText="CUIT" HtmlEncode="true" />
<asp:BoundField DataField="Telefono" HeaderText="Teléfono" HtmlEncode="true" />
<asp:BoundField DataField="Email" HeaderText="Correo" HtmlEncode="true" />
<asp:BoundField DataField="Estado" HeaderText="Estado" HtmlEncode="true" />
<asp:TemplateField>
<ItemTemplate>
<asp:LinkButton runat="server" CssClass="btn btn-sm btn-outline-secondary" CommandName="DetalleProveedor" CommandArgument='<%# Eval("Id") %>' Text="Compras" />
</ItemTemplate>
</asp:TemplateField>
<asp:TemplateField>
<ItemTemplate>
<asp:LinkButton runat="server" CssClass="btn btn-sm btn-outline-secondary" CommandName="EditarProveedor" CommandArgument='<%# Eval("Id") %>' Text="Editar" Visible="<%# GestionDeStock.SeguridadWeb.PuedeEditarProveedores %>" />
</ItemTemplate>
</asp:TemplateField>
<asp:TemplateField>
<ItemTemplate>
<asp:LinkButton runat="server" CssClass="btn btn-sm btn-outline-secondary" CommandName="DesactivarProveedor" CommandArgument='<%# Eval("Id") %>' Text="Desactivar" Visible='<%# GestionDeStock.SeguridadWeb.PuedeDesactivarProveedores && (bool)Eval("Activo") %>' OnClientClick="return confirm('¿Desactivar este proveedor?');" />
<asp:LinkButton runat="server" CssClass="btn btn-sm btn-outline-secondary" CommandName="ActivarProveedor" CommandArgument='<%# Eval("Id") %>' Text="Activar" Visible='<%# GestionDeStock.SeguridadWeb.PuedeActivarProveedores && !(bool)Eval("Activo") %>' OnClientClick="return confirm('¿Activar este proveedor?');" />
</ItemTemplate>
</asp:TemplateField>
</Columns>
</asp:GridView>
</div>
</div>
</div>
<asp:Panel ID="pnlEdicion" runat="server" Visible="false">
<div class="card border-0 shadow-sm mb-4">
<div class="card-body p-4">
<h2 class="h5">
<asp:Literal ID="litTitulo" runat="server" />
</h2>
<div class="row g-3">
<div class="col-12 col-md-6">
<asp:Label runat="server" AssociatedControlID="txtNombre" CssClass="form-label" Text="Nombre" />
<asp:TextBox ID="txtNombre" runat="server" CssClass="form-control" MaxLength="150" Text="" />
</div>
<div class="col-12 col-md-6">
<asp:Label runat="server" AssociatedControlID="txtCuit" CssClass="form-label" Text="CUIT" />
<asp:TextBox ID="txtCuit" runat="server" CssClass="form-control" MaxLength="20" Text="" />
</div>
<div class="col-12 col-md-6">
<asp:Label runat="server" AssociatedControlID="txtTelefono" CssClass="form-label" Text="Teléfono" />
<asp:TextBox ID="txtTelefono" runat="server" CssClass="form-control" MaxLength="40" Text="" />
</div>
<div class="col-12 col-md-6">
<asp:Label runat="server" AssociatedControlID="txtEmail" CssClass="form-label" Text="Correo electrónico" />
<asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" MaxLength="254" Text="" />
</div>
<div class="col-12 col-md-6">
<asp:Label runat="server" AssociatedControlID="txtDireccion" CssClass="form-label" Text="Dirección" />
<asp:TextBox ID="txtDireccion" runat="server" CssClass="form-control" MaxLength="250" Text="" />
</div>
</div>
<div class="d-flex gap-2 mt-3">
<asp:Button ID="btnGuardar" runat="server" Text="Guardar proveedor" OnClick="Guardar_Click" CssClass="btn btn-success"  />
<asp:Button ID="btnCancelar" runat="server" Text="Cancelar" OnClick="Cancelar_Click" CssClass="btn btn-outline-secondary"  />
</div>
</div>
</div>
</asp:Panel>
<asp:Panel ID="pnlDetalle" runat="server" Visible="false">
<div class="card border-0 shadow-sm mb-4">
<div class="card-body p-4">
<h2 class="h5">
<asp:Literal ID="litDetalle" runat="server" Mode="Encode" />
</h2>
<p>
<asp:Literal ID="litDireccion" runat="server" Mode="Encode" />
</p>
<p>
<asp:Literal ID="litTotalComprado" runat="server" Mode="Encode" />
</p>
<div class="table-responsive">
<asp:GridView ID="gvCompras" runat="server" AutoGenerateColumns="false" CssClass="table table-hover align-middle" GridLines="None" EmptyDataText="No hay registros para mostrar.">
<HeaderStyle CssClass="table-light" />
<PagerStyle CssClass="pagination-container" />
<Columns>
<asp:BoundField DataField="Id" HeaderText="Ingreso" HtmlEncode="true" />
<asp:BoundField DataField="Fecha" HeaderText="Fecha" HtmlEncode="true" DataFormatString="{0:dd/MM/yyyy HH:mm}" />
<asp:BoundField DataField="Comprobante" HeaderText="Comprobante" HtmlEncode="true" />
<asp:BoundField DataField="Estado" HeaderText="Estado" HtmlEncode="true" />
<asp:BoundField DataField="Total" HeaderText="Importe" HtmlEncode="true" DataFormatString="{0:C2}" />
</Columns>
</asp:GridView>
</div>
</div>
</div>
</asp:Panel>
</asp:Content>
