<%@ Page Language="C#" MasterPageFile="~/Paginas/SiteMaster.master" AutoEventWireup="true" CodeBehind="HistorialVentas.aspx.cs" Inherits="GestionDeStock.Ventas.HistorialVentas" Culture="es-AR" UICulture="es" %>
<asp:Content ID="Head" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Body" ContentPlaceHolderID="MainContent" runat="server">
<div class="d-flex flex-wrap justify-content-between align-items-center gap-3 mb-4">
<div>
<h1 class="h3 fw-bold mb-1">Historial de ventas</h1>
<p class="text-secondary mb-0">Consulta, detalle y exportación de las ventas reales</p>
</div>
<span class="badge text-bg-success p-2">Módulo Ventas</span>
</div>
<asp:Panel ID="pnlMensaje" runat="server" Visible="false" role="alert">
<asp:Literal ID="litMensaje" runat="server" Mode="Encode" />
</asp:Panel>
<div class="row g-3 mb-4">
<div class="col-12 col-sm-6 col-xl-3">
<div class="card border-0 shadow-sm mb-4">
<div class="card-body p-4">
<div class="text-secondary mb-2">Ventas encontradas</div>
<div class="h3 fw-bold mb-0">
<asp:Literal ID="litCantidad" runat="server" Text="—" />
</div>
</div>
</div>
</div>
<div class="col-12 col-sm-6 col-xl-3">
<div class="card border-0 shadow-sm mb-4">
<div class="card-body p-4">
<div class="text-secondary mb-2">Total confirmado del filtro</div>
<div class="h3 fw-bold mb-0">
<asp:Literal ID="litFacturacion" runat="server" Text="—" />
</div>
</div>
</div>
</div>
<div class="col-12 col-sm-6 col-xl-3">
<div class="card border-0 shadow-sm mb-4">
<div class="card-body p-4">
<div class="text-secondary mb-2">Ticket promedio confirmado</div>
<div class="h3 fw-bold mb-0">
<asp:Literal ID="litPromedio" runat="server" Text="—" />
</div>
</div>
</div>
</div>
<div class="col-12 col-sm-6 col-xl-3">
<div class="card border-0 shadow-sm mb-4">
<div class="card-body p-4">
<div class="text-secondary mb-2">Confirmadas hoy en el filtro</div>
<div class="h3 fw-bold mb-0">
<asp:Literal ID="litHoy" runat="server" Text="—" />
</div>
</div>
</div>
</div>
</div>
<div class="card border-0 shadow-sm mb-4">
<div class="card-body p-4">
<h2 class="h5 fw-bold mb-3">Listado de ventas</h2>
<asp:Panel runat="server" CssClass="lista-herramientas" DefaultButton="btnBuscar" data-filtro-automatico="true">
<div class="lista-campo">
<asp:Label runat="server" AssociatedControlID="txtDesde" CssClass="form-label" Text="Desde" />
<asp:TextBox ID="txtDesde" runat="server" CssClass="form-control form-control-sm" MaxLength="10" Text="" TextMode="Date" />
</div>
<div class="lista-campo">
<asp:Label runat="server" AssociatedControlID="txtHasta" CssClass="form-label" Text="Hasta" />
<asp:TextBox ID="txtHasta" runat="server" CssClass="form-control form-control-sm" MaxLength="10" Text="" TextMode="Date" />
</div>
<div class="lista-campo">
<asp:Label runat="server" AssociatedControlID="txtBuscar" CssClass="form-label" Text="Número o cliente" />
<asp:TextBox ID="txtBuscar" runat="server" CssClass="form-control form-control-sm" MaxLength="150" Text="" />
</div>
<div class="lista-campo">
<asp:Label runat="server" AssociatedControlID="ddlPago" CssClass="form-label" Text="Forma de pago" />
<asp:DropDownList ID="ddlPago" runat="server" CssClass="form-select form-select-sm">
</asp:DropDownList>
</div>
<div class="lista-campo">
<asp:Label runat="server" AssociatedControlID="ddlEstado" CssClass="form-label" Text="Estado" />
<asp:DropDownList ID="ddlEstado" runat="server" CssClass="form-select form-select-sm">
<asp:ListItem Value="" Text="Todos" />
<asp:ListItem Value="Confirmada" Text="Confirmada" />
<asp:ListItem Value="Pendiente" Text="Pendiente" />
<asp:ListItem Value="Anulada" Text="Anulada" />
</asp:DropDownList>
</div>
<div class="lista-campo">
<asp:Label runat="server" AssociatedControlID="ddlOrden" CssClass="form-label" Text="Orden" />
<asp:DropDownList ID="ddlOrden" runat="server" CssClass="form-select form-select-sm">
<asp:ListItem Value="reciente" Text="Más recientes" />
<asp:ListItem Value="antigua" Text="Más antiguas" />
<asp:ListItem Value="mayor" Text="Mayor importe" />
<asp:ListItem Value="menor" Text="Menor importe" />
</asp:DropDownList>
</div>
<div class="lista-acciones">
<asp:Button ID="btnBuscar" runat="server" data-aplicar-filtro="true" Text="Buscar" OnClick="Buscar_Click" CssClass="btn btn-sm btn-success"  />
<asp:Button ID="btnLimpiar" runat="server" Text="Limpiar" OnClick="Limpiar_Click" CssClass="btn btn-sm btn-outline-secondary"  />
<asp:Button ID="btnExportar" runat="server" Text="Exportar CSV" OnClick="Exportar_Click" CssClass="btn btn-sm btn-outline-secondary"  />
</div>
</asp:Panel>
<div class="table-responsive">
<asp:GridView ID="gvVentas" runat="server" AutoGenerateColumns="false" CssClass="table table-hover align-middle" GridLines="None" EmptyDataText="No hay registros para mostrar." OnRowCommand="Ventas_Command" AllowPaging="true" PageSize="15" OnPageIndexChanging="gvVentas_PageIndexChanging">
<HeaderStyle CssClass="table-light" />
<PagerStyle CssClass="pagination-container" />
<Columns>
<asp:BoundField DataField="Id" HeaderText="N.º" HtmlEncode="true" />
<asp:BoundField DataField="Fecha" HeaderText="Fecha" HtmlEncode="true" DataFormatString="{0:dd/MM/yyyy HH:mm}" />
<asp:BoundField DataField="Cliente" HeaderText="Cliente" HtmlEncode="true" />
<asp:BoundField DataField="Unidades" HeaderText="Unidades" HtmlEncode="true" DataFormatString="{0:#,##0.###}" />
<asp:BoundField DataField="FormasPago" HeaderText="Forma de pago" HtmlEncode="true" />
<asp:BoundField DataField="Total" HeaderText="Total" HtmlEncode="true" DataFormatString="{0:C2}" />
<asp:BoundField DataField="Estado" HeaderText="Estado" HtmlEncode="true" />
<asp:TemplateField>
<ItemTemplate>
<asp:LinkButton runat="server" CssClass="btn btn-sm btn-outline-secondary" Visible='<%# GestionDeStock.SeguridadWeb.PuedeVerDetalleHistorial %>' CommandName="VerVenta" CommandArgument='<%# Eval("Id") %>' Text="Ver detalle" />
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
<asp:Literal ID="litTituloDetalle" runat="server" Mode="Encode" />
</h2>
<p>
<asp:Literal ID="litDatos" runat="server" Mode="Encode" />
</p>
<p>
<asp:Literal ID="litObservaciones" runat="server" Mode="Encode" />
</p>
<div class="table-responsive">
<asp:GridView ID="gvDetalles" runat="server" AutoGenerateColumns="false" CssClass="table table-hover align-middle" GridLines="None" EmptyDataText="No hay registros para mostrar.">
<HeaderStyle CssClass="table-light" />
<PagerStyle CssClass="pagination-container" />
<Columns>
<asp:BoundField DataField="Codigo" HeaderText="Código" HtmlEncode="true" />
<asp:BoundField DataField="Nombre" HeaderText="Producto" HtmlEncode="true" />
<asp:BoundField DataField="Cantidad" HeaderText="Cantidad" HtmlEncode="true" DataFormatString="{0:#,##0.###}" />
<asp:BoundField DataField="PrecioUnitario" HeaderText="Precio unitario" HtmlEncode="true" DataFormatString="{0:C2}" />
<asp:BoundField DataField="Subtotal" HeaderText="Subtotal" HtmlEncode="true" DataFormatString="{0:C2}" />
</Columns>
</asp:GridView>
</div>
<p class="fw-bold">
<asp:Literal ID="litTotales" runat="server" Mode="Encode" />
</p>
<h3 class="h6">Pagos registrados</h3>
<div class="table-responsive">
<asp:GridView ID="gvPagos" runat="server" AutoGenerateColumns="false" CssClass="table table-hover align-middle" GridLines="None" EmptyDataText="No hay registros para mostrar.">
<HeaderStyle CssClass="table-light" />
<PagerStyle CssClass="pagination-container" />
<Columns>
<asp:BoundField DataField="FormaPago" HeaderText="Forma de pago" HtmlEncode="true" />
<asp:BoundField DataField="Importe" HeaderText="Importe" HtmlEncode="true" DataFormatString="{0:C2}" />
</Columns>
</asp:GridView>
</div>
<p class="text-secondary">
<asp:Literal ID="litEstadoPago" runat="server" Mode="Encode" />
</p>
</div>
</div>
</asp:Panel>
</asp:Content>