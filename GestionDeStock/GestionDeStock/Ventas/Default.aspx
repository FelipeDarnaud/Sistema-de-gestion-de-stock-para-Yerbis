<%@ Page Language="C#" MasterPageFile="~/Paginas/SiteMaster.master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="GestionDeStock.Ventas.Default" Culture="es-AR" UICulture="es" %>
<asp:Content ID="Head" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Body" ContentPlaceHolderID="MainContent" runat="server">
<div class="panel-portada panel-portada--ventas d-flex flex-wrap justify-content-between align-items-center gap-3 mb-3">
<div>
<h1 class="h3 fw-bold mb-1">Dashboard de ventas</h1>
<p class="text-secondary mb-0">Resumen de las ventas registradas en YerbisStock</p>
</div>
</div>
<asp:Panel ID="pnlMensaje" runat="server" Visible="false" role="alert">
<asp:Literal ID="litMensaje" runat="server" Mode="Encode" />
</asp:Panel>
<div class="d-flex flex-wrap gap-2 mb-4">
<% if (GestionDeStock.SeguridadWeb.PuedeRegistrarVentas) { %>
<a href="RegistrarVenta.aspx" class="btn btn-success">Registrar venta</a>
<% } %>
<% if (GestionDeStock.SeguridadWeb.PuedeVerHistorialVentas) { %><a href="HistorialVentas.aspx" class="btn btn-outline-secondary">Ver historial</a><% } %>
</div>
<asp:Panel runat="server" CssClass="lista-herramientas mt-3" DefaultButton="btnPeriodo" data-filtro-automatico="true">
    <div>
        <asp:Label runat="server" AssociatedControlID="txtDesde" CssClass="form-label" Text="Desde" />
        <asp:TextBox ID="txtDesde" runat="server" TextMode="Date" CssClass="form-control form-control-sm" />
    </div>
    <div>
        <asp:Label runat="server" AssociatedControlID="txtHasta" CssClass="form-label" Text="Hasta" />
        <asp:TextBox ID="txtHasta" runat="server" TextMode="Date" CssClass="form-control form-control-sm" />
    </div>
    <asp:Button ID="btnPeriodo" runat="server" data-aplicar-filtro="true" Text="Aplicar período" OnClick="Periodo_Click" CssClass="btn btn-sm btn-success" />
</asp:Panel>
<asp:PlaceHolder ID="phResumen" runat="server" Visible="false">
<p class="text-secondary small"><asp:Literal ID="litPeriodo" runat="server" Mode="Encode" /> · Indicadores de ventas confirmadas</p>
<div class="panel-graficos mb-4">
    <asp:Literal ID="litPanelResumen" runat="server" />
    <asp:Literal ID="litPanelPagos" runat="server" />
    <asp:Literal ID="litPanelProductos" runat="server" />
    <asp:Literal ID="litPanelActividad" runat="server" />
</div>
<div class="card border-0 shadow-sm mb-4">
<div class="card-body p-4">
<h2 class="h5 fw-bold mb-3">Productos más vendidos del período</h2>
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
<h2 class="h5 fw-bold mb-3">Ventas recientes del período</h2>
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
<asp:TemplateField><ItemTemplate>
    <asp:HyperLink runat="server" Text="Ver detalle" CssClass="btn btn-sm btn-outline-secondary"
        Visible='<%# GestionDeStock.SeguridadWeb.PuedeVerDetalleHistorial %>' NavigateUrl='<%# Eval("IdVenta", "HistorialVentas.aspx?id={0}") %>' />
</ItemTemplate></asp:TemplateField>
</Columns>
</asp:GridView>
</div>
</div>
</div>
</asp:PlaceHolder>
<script src="<%= ((GestionDeStock.SiteMaster)Master).RecursoVersionado("~/Scripts/GraficosPanel.js") %>"></script>
</asp:Content>
