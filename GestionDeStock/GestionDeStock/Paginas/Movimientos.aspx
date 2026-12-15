<%@ Page Language="C#" MasterPageFile="~/Paginas/SiteMaster.master" AutoEventWireup="true" CodeBehind="Movimientos.aspx.cs" Inherits="GestionDeStock.Paginas.Movimientos" Culture="es-AR" UICulture="es" %>
<asp:Content ID="Head" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Body" ContentPlaceHolderID="MainContent" runat="server">
<div class="d-flex flex-wrap justify-content-between align-items-center gap-3 mb-4">
<div>
<h1 class="h3 fw-bold mb-1">Movimientos de stock</h1>
<p class="text-secondary mb-0">Historial real de entradas y salidas del inventario</p>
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
<div class="text-secondary mb-2">Movimientos encontrados</div>
<div class="h2 fw-bold mb-0">
<asp:Literal ID="litTotal" runat="server" Text="—" />
</div>
</div>
</div>
</div>
<div class="col-12 col-md-4">
<div class="card border-0 shadow-sm mb-4">
<div class="card-body p-4">
<div class="text-secondary mb-2">Confirmados en el filtro</div>
<div class="h2 fw-bold mb-0">
<asp:Literal ID="litConfirmados" runat="server" Text="—" />
</div>
</div>
</div>
</div>
<div class="col-12 col-md-4">
<div class="card border-0 shadow-sm mb-4">
<div class="card-body p-4">
<div class="text-secondary mb-2">Pendientes en el filtro</div>
<div class="h2 fw-bold mb-0">
<asp:Literal ID="litPendientes" runat="server" Text="—" />
</div>
</div>
</div>
</div>
</div>
<div class="card border-0 shadow-sm mb-4">
<div class="card-body p-4">
<h2 class="h5 fw-bold mb-3">Filtrar movimientos</h2>
<div class="row g-3">
<div class="col-12 col-md-6">
<asp:Label runat="server" AssociatedControlID="ddlTipo" CssClass="form-label" Text="Tipo de movimiento" />
<asp:DropDownList ID="ddlTipo" runat="server" CssClass="form-select">
</asp:DropDownList>
</div>
<div class="col-12 col-md-6">
<asp:Label runat="server" AssociatedControlID="txtDesde" CssClass="form-label" Text="Desde" />
<asp:TextBox ID="txtDesde" runat="server" CssClass="form-control" MaxLength="10" Text="" TextMode="Date" />
</div>
<div class="col-12 col-md-6">
<asp:Label runat="server" AssociatedControlID="txtHasta" CssClass="form-label" Text="Hasta" />
<asp:TextBox ID="txtHasta" runat="server" CssClass="form-control" MaxLength="10" Text="" TextMode="Date" />
</div>
<div class="col-12 col-md-6">
<asp:Label runat="server" AssociatedControlID="ddlEstado" CssClass="form-label" Text="Estado" />
<asp:DropDownList ID="ddlEstado" runat="server" CssClass="form-select">
<asp:ListItem Value="" Text="Todos" />
<asp:ListItem Value="Confirmado" Text="Confirmado" />
<asp:ListItem Value="Pendiente" Text="Pendiente" />
<asp:ListItem Value="Anulado" Text="Anulado" />
</asp:DropDownList>
</div>
</div>
<div class="d-flex gap-2 mt-3">
<asp:Button ID="btnBuscar" runat="server" Text="Buscar" OnClick="Buscar_Click" CssClass="btn btn-success"  />
<asp:Button ID="btnLimpiar" runat="server" Text="Limpiar" OnClick="Limpiar_Click" CssClass="btn btn-outline-secondary"  />
</div>
</div>
</div>
<div class="card border-0 shadow-sm mb-4">
<div class="card-body p-4">
<h2 class="h5 fw-bold mb-3">Historial de movimientos</h2>
<div class="table-responsive">
<asp:GridView ID="gvMovimientos" runat="server" AutoGenerateColumns="false" CssClass="table table-hover align-middle" GridLines="None" EmptyDataText="No hay registros para mostrar." OnRowCommand="Movimientos_Command" AllowPaging="true" PageSize="15" OnPageIndexChanging="gvMovimientos_PageIndexChanging">
<HeaderStyle CssClass="table-light" />
<PagerStyle CssClass="pagination-container" />
<Columns>
<asp:BoundField DataField="Id" HeaderText="N.º" HtmlEncode="true" />
<asp:BoundField DataField="Fecha" HeaderText="Fecha y hora" HtmlEncode="true" DataFormatString="{0:dd/MM/yyyy HH:mm}" />
<asp:BoundField DataField="Tipo" HeaderText="Tipo" HtmlEncode="true" />
<asp:BoundField DataField="Motivo" HeaderText="Motivo" HtmlEncode="true" />
<asp:BoundField DataField="Responsable" HeaderText="Responsable" HtmlEncode="true" />
<asp:BoundField DataField="Estado" HeaderText="Estado" HtmlEncode="true" />
<asp:TemplateField>
<ItemTemplate>
<asp:LinkButton runat="server" CssClass="btn btn-sm btn-outline-secondary" CommandName="VerMovimiento" CommandArgument='<%# Eval("Id") %>' Text="Ver detalle" />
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
<asp:Literal ID="litObservaciones" runat="server" Mode="Encode" />
</p>
<asp:Panel ID="pnlImporte" runat="server" Visible="false" CssClass="fw-bold mb-3">
    <asp:Literal ID="litImporte" runat="server" Mode="Encode" />
</asp:Panel>
<div class="table-responsive">
<asp:GridView ID="gvDetalles" runat="server" AutoGenerateColumns="false" CssClass="table table-hover align-middle" GridLines="None" EmptyDataText="No hay registros para mostrar.">
<HeaderStyle CssClass="table-light" />
<PagerStyle CssClass="pagination-container" />
<Columns>
<asp:BoundField DataField="Codigo" HeaderText="Código" HtmlEncode="true" />
<asp:BoundField DataField="Nombre" HeaderText="Producto" HtmlEncode="true" />
<asp:BoundField DataField="Cantidad" HeaderText="Cantidad" HtmlEncode="true" DataFormatString="{0:#,##0.###}" />
<asp:BoundField DataField="StockAnterior" HeaderText="Stock anterior" HtmlEncode="true" DataFormatString="{0:#,##0.###}" />
<asp:BoundField DataField="StockPosterior" HeaderText="Stock resultante" HtmlEncode="true" DataFormatString="{0:#,##0.###}" />
</Columns>
</asp:GridView>
</div>
</div>
</div>
</asp:Panel>
</asp:Content>
