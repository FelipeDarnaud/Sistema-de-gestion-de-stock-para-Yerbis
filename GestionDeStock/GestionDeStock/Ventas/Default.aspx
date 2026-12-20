<%@ Page Language="C#" MasterPageFile="~/Paginas/SiteMaster.master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="GestionDeStock.Ventas.Default" Culture="es-AR" UICulture="es" %>
<asp:Content ID="Head" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Body" ContentPlaceHolderID="MainContent" runat="server">
<div class="d-flex flex-wrap justify-content-between align-items-center gap-3 mb-4">
<div>
<h1 class="h3 fw-bold mb-1">Dashboard de ventas</h1>
<p class="text-secondary mb-0">Resumen de las ventas registradas en YerbisStock</p>
</div>
<span class="badge text-bg-success p-2">Módulo Ventas</span>
</div>
<asp:Panel ID="pnlMensaje" runat="server" Visible="false" role="alert">
<asp:Literal ID="litMensaje" runat="server" Mode="Encode" />
</asp:Panel>
<div class="d-flex flex-wrap gap-2 mb-4">
<% if (GestionDeStock.SeguridadWeb.PuedeRegistrarVentas) { %>
<a href="RegistrarVenta.aspx" class="btn btn-success">Registrar venta</a>
<% } %>
<a href="HistorialVentas.aspx" class="btn btn-outline-secondary">Ver historial</a>
</div>
<p class="text-secondary">
<asp:Literal ID="litPeriodo" runat="server" Mode="Encode" />
</p>
<div class="row g-3 mb-4">
<div class="col-12 col-sm-6 col-xl-3">
<div class="card border-0 shadow-sm mb-4">
<div class="card-body p-4">
<div class="text-secondary mb-2">Ventas confirmadas hoy</div>
<div class="h3 fw-bold mb-0">
<asp:Literal ID="litHoy" runat="server" Text="—" />
</div>
</div>
</div>
</div>
<div class="col-12 col-sm-6 col-xl-3">
<div class="card border-0 shadow-sm mb-4">
<div class="card-body p-4">
<div class="text-secondary mb-2">Facturación del mes</div>
<div class="h3 fw-bold mb-0">
<asp:Literal ID="litFacturacion" runat="server" Text="—" />
</div>
</div>
</div>
</div>
<div class="col-12 col-sm-6 col-xl-3">
<div class="card border-0 shadow-sm mb-4">
<div class="card-body p-4">
<div class="text-secondary mb-2">Ventas confirmadas del mes</div>
<div class="h3 fw-bold mb-0">
<asp:Literal ID="litMes" runat="server" Text="—" />
</div>
</div>
</div>
</div>
<div class="col-12 col-sm-6 col-xl-3">
<div class="card border-0 shadow-sm mb-4">
<div class="card-body p-4">
<div class="text-secondary mb-2">Ticket promedio del mes</div>
<div class="h3 fw-bold mb-0">
<asp:Literal ID="litPromedio" runat="server" Text="—" />
</div>
</div>
</div>
</div>
</div>
<div class="card border-0 shadow-sm mb-4">
<div class="card-body p-4">
<h2 class="h5 fw-bold mb-3">Últimos 7 días</h2>
<p class="text-secondary">Facturación confirmada por día, incluido hoy.</p>
<asp:Repeater ID="rptSemana" runat="server">
<ItemTemplate>
<div class="mb-3">
<div class="d-flex justify-content-between gap-3">
<span>
<%#: Eval("Dia") %>
</span>
<strong>
<%#: Eval("Importe", "{0:C2}") %>
</strong>
</div>
<div class="progress mt-1" style="height:14px">
<div class="progress-bar bg-success" style='width:<%# Eval("Ancho") %>%'>
</div>
</div>
</div>
</ItemTemplate>
</asp:Repeater>
</div>
</div>
<div class="card border-0 shadow-sm mb-4">
<div class="card-body p-4">
<h2 class="h5 fw-bold mb-3">Productos más vendidos · histórico confirmado</h2>
<div class="table-responsive">
<asp:GridView ID="gvProductos" runat="server" AutoGenerateColumns="false" CssClass="table table-hover align-middle" GridLines="None" EmptyDataText="No hay registros para mostrar.">
<HeaderStyle CssClass="table-light" />
<PagerStyle CssClass="pagination-container" />
<Columns>
<asp:BoundField DataField="Nombre" HeaderText="Producto" HtmlEncode="true" />
<asp:BoundField DataField="Cantidad" HeaderText="Unidades vendidas" HtmlEncode="true" DataFormatString="{0:#,##0.###}" />
<asp:BoundField DataField="Importe" HeaderText="Importe antes de descuentos" HtmlEncode="true" DataFormatString="{0:C2}" />
</Columns>
</asp:GridView>
</div>
</div>
</div>
<div class="card border-0 shadow-sm mb-4">
<div class="card-body p-4">
<h2 class="h5 fw-bold mb-3">Últimas ventas</h2>
<div class="table-responsive">
<asp:GridView ID="gvUltimas" runat="server" AutoGenerateColumns="false" CssClass="table table-hover align-middle" GridLines="None" EmptyDataText="No hay registros para mostrar.">
<HeaderStyle CssClass="table-light" />
<PagerStyle CssClass="pagination-container" />
<Columns>
<asp:BoundField DataField="IdVenta" HeaderText="N.º" HtmlEncode="true" />
<asp:BoundField DataField="Fecha" HeaderText="Fecha" HtmlEncode="true" DataFormatString="{0:dd/MM/yyyy HH:mm}" />
<asp:BoundField DataField="Cliente" HeaderText="Cliente" HtmlEncode="true" />
<asp:BoundField DataField="Total" HeaderText="Total" HtmlEncode="true" DataFormatString="{0:C2}" />
<asp:BoundField DataField="Estado" HeaderText="Estado" HtmlEncode="true" />
<asp:HyperLinkField Text="Ver detalle" DataNavigateUrlFields="IdVenta" DataNavigateUrlFormatString="HistorialVentas.aspx?id={0}" ControlStyle-CssClass="btn btn-sm btn-outline-secondary" />
</Columns>
</asp:GridView>
</div>
</div>
</div>
</asp:Content>