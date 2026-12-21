<%@ Page Language="C#" MasterPageFile="~/Paginas/SiteMaster.master" AutoEventWireup="true" CodeBehind="Productos.aspx.cs" Inherits="GestionDeStock.Paginas.Productos" Culture="es-AR" UICulture="es" %>
<asp:Content ID="Head" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Body" ContentPlaceHolderID="MainContent" runat="server">
<div class="d-flex flex-wrap justify-content-between align-items-center gap-3 mb-4">
<div>
<h1 class="h3 fw-bold mb-1">Productos</h1>
<p class="text-secondary mb-0">Administración y control de productos del inventario</p>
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
<div class="text-secondary mb-2">Productos registrados</div>
<div class="h2 fw-bold mb-0">
<asp:Literal ID="litTotal" runat="server" Text="—" />
</div>
</div>
</div>
</div>
<div class="col-12 col-md-4">
<div class="card border-0 shadow-sm mb-4">
<div class="card-body p-4">
<div class="text-secondary mb-2">Productos activos</div>
<div class="h2 fw-bold mb-0">
<asp:Literal ID="litActivos" runat="server" Text="—" />
</div>
</div>
</div>
</div>
<div class="col-12 col-md-4">
<div class="card border-0 shadow-sm mb-4">
<div class="card-body p-4">
<div class="text-secondary mb-2">Activos con stock bajo</div>
<div class="h2 fw-bold mb-0">
<asp:Literal ID="litBajo" runat="server" Text="—" />
</div>
</div>
</div>
</div>
</div>
<div class="card border-0 shadow-sm mb-4">
<div class="card-body p-4">
<h2 class="h5 fw-bold mb-3">Listado de productos</h2>
<asp:Panel runat="server" CssClass="lista-herramientas" DefaultButton="btnBuscar" data-filtro-automatico="true">
<div class="lista-campo">
<asp:Label runat="server" AssociatedControlID="txtBuscar" CssClass="form-label" Text="Nombre o código" />
<asp:TextBox ID="txtBuscar" runat="server" CssClass="form-control form-control-sm" MaxLength="150" Text="" />
</div>
<div class="lista-campo">
<asp:Label runat="server" AssociatedControlID="ddlFiltroCategoria" CssClass="form-label" Text="Categoría" />
<asp:DropDownList ID="ddlFiltroCategoria" runat="server" CssClass="form-select form-select-sm">
</asp:DropDownList>
</div>
<div class="lista-campo">
<asp:Label runat="server" AssociatedControlID="ddlFiltroEstado" CssClass="form-label" Text="Estado" />
<asp:DropDownList ID="ddlFiltroEstado" runat="server" CssClass="form-select form-select-sm">
<asp:ListItem Value="" Text="Todos" />
<asp:ListItem Value="activo" Text="Activos" />
<asp:ListItem Value="inactivo" Text="Inactivos" />
</asp:DropDownList>
</div>
<div class="lista-campo">
<asp:Label runat="server" AssociatedControlID="ddlStock" CssClass="form-label" Text="Stock" />
<asp:DropDownList ID="ddlStock" runat="server" CssClass="form-select form-select-sm">
<asp:ListItem Value="" Text="Todos" />
<asp:ListItem Value="normal" Text="Stock suficiente" />
<asp:ListItem Value="bajo" Text="Igual o inferior al mínimo" />
<asp:ListItem Value="cero" Text="Sin stock" />
</asp:DropDownList>
</div>
<div class="lista-acciones">
<asp:Button ID="btnBuscar" runat="server" data-aplicar-filtro="true" Text="Buscar" OnClick="Buscar_Click" CssClass="btn btn-sm btn-success"  />
<asp:Button ID="btnLimpiar" runat="server" Text="Limpiar" OnClick="Limpiar_Click" CssClass="btn btn-sm btn-outline-secondary"  />
</div>
</asp:Panel>
<asp:Button ID="btnNuevo" runat="server" Text="Nuevo producto" OnClick="Nuevo_Click" CssClass="btn btn-success"  />
<div class="mt-3">
<asp:Literal ID="litResultados" runat="server" />
</div>
<div class="table-responsive">
<asp:GridView ID="gvProductos" runat="server" AutoGenerateColumns="false" CssClass="table table-hover align-middle" GridLines="None" EmptyDataText="No hay registros para mostrar." OnRowCommand="Productos_Command" AllowPaging="true" PageSize="15" OnPageIndexChanging="gvProductos_PageIndexChanging">
<HeaderStyle CssClass="table-light" />
<PagerStyle CssClass="pagination-container" />
<Columns>
<asp:BoundField DataField="Codigo" HeaderText="Código" HtmlEncode="true" />
<asp:BoundField DataField="Nombre" HeaderText="Producto" HtmlEncode="true" />
<asp:BoundField DataField="Categoria" HeaderText="Categoría" HtmlEncode="true" />
<asp:BoundField DataField="StockActual" HeaderText="Stock actual" HtmlEncode="true" DataFormatString="{0:#,##0.###}" />
<asp:BoundField DataField="StockMinimo" HeaderText="Stock mínimo" HtmlEncode="true" DataFormatString="{0:#,##0.###}" />
<asp:BoundField DataField="PrecioVentaActual" HeaderText="Precio de venta" HtmlEncode="true" DataFormatString="{0:C2}" />
<asp:TemplateField HeaderText="Estado"><ItemTemplate>
    <span class='<%# (string)Eval("Estado") == "Inactivo" ? "estado estado--neutro"
        : (decimal)Eval("StockActual") <= 0 ? "estado estado--alerta"
        : (decimal)Eval("StockActual") <= (decimal)Eval("StockMinimo") ? "estado estado--espera" : "estado estado--bien" %>'>
        <%#: Eval("Estado") %>
    </span>
</ItemTemplate></asp:TemplateField>
<asp:TemplateField>
<ItemTemplate>
<asp:LinkButton runat="server" CssClass="btn btn-sm btn-outline-secondary" CommandName="EditarProducto" CommandArgument='<%# Eval("Id") %>' Text="Editar" Visible="<%# GestionDeStock.SeguridadWeb.PuedeEditarProductos %>" />
</ItemTemplate>
</asp:TemplateField>
<asp:TemplateField>
<ItemTemplate>
<asp:LinkButton runat="server" CssClass="btn btn-sm btn-outline-secondary" CommandName="DesactivarProducto" CommandArgument='<%# Eval("Id") %>' Text="Desactivar" Visible='<%# GestionDeStock.SeguridadWeb.PuedeDesactivarProductos && (bool)Eval("Activo") %>' OnClientClick="return confirm('¿Desactivar este producto?');" />
<asp:LinkButton runat="server" CssClass="btn btn-sm btn-outline-secondary" CommandName="ActivarProducto" CommandArgument='<%# Eval("Id") %>' Text="Activar" Visible='<%# GestionDeStock.SeguridadWeb.PuedeActivarProductos && !(bool)Eval("Activo") %>' OnClientClick="return confirm('¿Activar este producto?');" />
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
<p class="text-secondary">El stock se actualiza desde Ingreso de mercadería. Los productos nuevos comienzan sin stock.</p>
<div class="row g-3">
<div class="col-12 col-md-6">
<asp:Label runat="server" AssociatedControlID="txtCodigo" CssClass="form-label" Text="Código" />
<asp:TextBox ID="txtCodigo" runat="server" CssClass="form-control bg-body-secondary" ReadOnly="true" />
<small class="text-secondary">El código se asigna al guardar. Si otra alta se guarda primero, se usa el siguiente disponible.</small>
</div>
<div class="col-12 col-md-6">
<asp:Label runat="server" AssociatedControlID="txtNombre" CssClass="form-label" Text="Nombre" />
<asp:TextBox ID="txtNombre" runat="server" CssClass="form-control" MaxLength="150" Text="" />
</div>
<div class="col-12 col-md-6">
<asp:Label runat="server" AssociatedControlID="ddlCategoria" CssClass="form-label" Text="Categoría activa" />
<asp:DropDownList ID="ddlCategoria" runat="server" CssClass="form-select">
</asp:DropDownList>
</div>
<div class="col-12 col-md-6">
<asp:Label runat="server" AssociatedControlID="txtDescripcion" CssClass="form-label" Text="Descripción" />
<asp:TextBox ID="txtDescripcion" runat="server" CssClass="form-control" MaxLength="500" Text="" />
</div>
<div class="col-12 col-md-6">
<asp:Label runat="server" AssociatedControlID="txtPrecio" CssClass="form-label" Text="Precio de venta" />
<asp:TextBox ID="txtPrecio" runat="server" CssClass="form-control" MaxLength="30" Text="0" />
</div>
<div class="col-12 col-md-6">
<asp:Label runat="server" AssociatedControlID="txtCosto" CssClass="form-label" Text="Costo actual" />
<asp:TextBox ID="txtCosto" runat="server" CssClass="form-control" MaxLength="30" Text="0" />
</div>
<div class="col-12 col-md-6">
<asp:Label runat="server" AssociatedControlID="txtMinimo" CssClass="form-label" Text="Stock mínimo" />
<asp:TextBox ID="txtMinimo" runat="server" CssClass="form-control" MaxLength="30" Text="0" />
</div>
</div>
<div class="d-flex gap-2 mt-3">
<asp:Button ID="btnGuardar" runat="server" Text="Guardar producto" OnClick="Guardar_Click" CssClass="btn btn-success"  />
<asp:Button ID="btnCancelar" runat="server" Text="Cancelar" OnClick="Cancelar_Click" CssClass="btn btn-outline-secondary"  />
</div>
</div>
</div>
</asp:Panel>
</asp:Content>
