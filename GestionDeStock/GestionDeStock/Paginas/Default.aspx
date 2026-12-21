<%@ Page Language="C#" MasterPageFile="~/Paginas/SiteMaster.master"
    AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="GestionDeStock.Default"
    Culture="es-AR" UICulture="es" %>

<asp:Content ID="Body" ContentPlaceHolderID="MainContent" runat="server">
    <div class="panel-portada panel-portada--stock d-flex flex-wrap justify-content-between align-items-center gap-3 mb-3">
        <div>
            <h1 class="h3 fw-bold mb-1">Panel de stock</h1>
            <p class="text-secondary mb-0">Inventario, pedidos abiertos y movimientos.</p>
        </div>
        <% if (GestionDeStock.SeguridadWeb.PuedeVerIngresos) { %>
<a href='<%= ResolveUrl("~/Paginas/IngresoStock.aspx") %>' class="btn btn-success">
            Registrar ingreso
        </a>
<% } %>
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
    <asp:Panel ID="pnlError" runat="server" Visible="false" CssClass="alert alert-warning mt-3" role="alert">
        <asp:Literal ID="litError" runat="server" Mode="Encode" />
    </asp:Panel>

    <asp:PlaceHolder ID="phResumen" runat="server" Visible="false">
        <h2 class="h5 mb-3">Inventario actual</h2>
        <div class="panel-graficos mb-4">
            <asp:Literal ID="litPanelInventario" runat="server" />
            <asp:Literal ID="litPanelPedidos" runat="server" />
            <asp:Literal ID="litPanelMovimientos" runat="server" />
            <asp:Literal ID="litPanelProyeccion" runat="server" />
        </div>
        <section class="card border-0 shadow-sm mb-4">
            <div class="card-body">
                <h2 class="h5">Stock virtual</h2>
                <p class="text-secondary">Stock actual + compras en camino − ventas por armar. Incluye todos los pedidos que siguen abiertos al consultar.</p>
                <div class="table-responsive">
                    <asp:GridView ID="gvProyeccion" runat="server" AutoGenerateColumns="false" GridLines="None"
                        CssClass="table table-hover align-middle mb-0" EmptyDataText="No hay productos para proyectar.">
                        <HeaderStyle CssClass="table-light" />
                        <Columns>
                            <asp:BoundField DataField="Codigo" HeaderText="Código" /><asp:BoundField DataField="Nombre" HeaderText="Producto" />
                            <asp:TemplateField HeaderText="Estado"><ItemTemplate><%#: (bool)Eval("Activo") ? "Activo" : "Inactivo" %></ItemTemplate></asp:TemplateField>
                            <asp:BoundField DataField="Actual" HeaderText="Actual" DataFormatString="{0:#,##0.###}" /><asp:BoundField DataField="EnCamino" HeaderText="En camino" DataFormatString="{0:#,##0.###}" /><asp:BoundField DataField="PorArmar" HeaderText="Por armar" DataFormatString="{0:#,##0.###}" />
                            <asp:TemplateField HeaderText="Virtual"><ItemTemplate>
                                <strong class='<%# (decimal)Eval("Virtual") <= 0m ? "estado estado--alerta" : "estado estado--bien" %>'><%#: Eval("Virtual","{0:#,##0.###}") %></strong>
                            </ItemTemplate></asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </section>
        <section class="card border-0 shadow-sm mb-4">
            <div class="card-body">
                <div class="d-flex flex-wrap justify-content-between align-items-start gap-2 mb-3">
                    <div>
                        <h2 class="h5 fw-bold mb-1">Prioridades de reposición</h2>
                        <p class="text-secondary mb-0">Hasta cinco productos activos. Primero aparecen los que no tienen stock.</p>
                    </div>
                    <% if (GestionDeStock.SeguridadWeb.PuedeVerProductos) { %>
<a href='<%= ResolveUrl("~/Paginas/Productos.aspx") %>' class="btn btn-outline-secondary btn-sm">
                        Ver productos
                    </a>
<% } %>
                </div>
                <div class="table-responsive">
                    <asp:GridView ID="gvReposicion" runat="server" AutoGenerateColumns="false"
                        CssClass="table table-hover align-middle mb-0" GridLines="None"
                        EmptyDataText="No hay productos activos para reponer.">
                        <HeaderStyle CssClass="table-light" />
                        <Columns>
                            <asp:BoundField DataField="Codigo" HeaderText="Código" />
                            <asp:BoundField DataField="Nombre" HeaderText="Producto" />
                            <asp:BoundField DataField="StockActual" HeaderText="Stock actual" DataFormatString="{0:#,##0.###}" />
                            <asp:BoundField DataField="StockMinimo" HeaderText="Stock mínimo" DataFormatString="{0:#,##0.###}" />
                            <asp:BoundField DataField="Faltante" HeaderText="Faltante para llegar al mínimo" DataFormatString="{0:#,##0.###}" />
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </section>

        <section class="card border-0 shadow-sm">
            <div class="card-body">
                <div class="d-flex flex-wrap justify-content-between align-items-start gap-2 mb-3">
                    <div><h2 class="h5 fw-bold mb-1">Movimientos confirmados</h2>
                    <p class="small text-secondary mb-0"><asp:Literal ID="litPeriodo" runat="server" Mode="Encode" /></p></div>
                    <% if (GestionDeStock.SeguridadWeb.PuedeVerMovimientos) { %>
<a href='<%= ResolveUrl("~/Paginas/Movimientos.aspx") %>' class="btn btn-outline-secondary btn-sm">
                        Ver historial de stock
                    </a>
<% } %>
                </div>
                <div class="table-responsive">
                    <asp:GridView ID="gvMovimientos" runat="server" AutoGenerateColumns="false"
                        CssClass="table table-hover align-middle mb-0" GridLines="None"
                        EmptyDataText="No hay movimientos confirmados en el período seleccionado.">
                        <HeaderStyle CssClass="table-light" />
                        <Columns>
                            <asp:BoundField DataField="IdMovimiento" HeaderText="N.º" />
                            <asp:BoundField DataField="Fecha" HeaderText="Fecha y hora" DataFormatString="{0:dd/MM/yyyy HH:mm}" />
                            <asp:BoundField DataField="Tipo" HeaderText="Tipo" />
                            <asp:BoundField DataField="Motivo" HeaderText="Motivo" />
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </section>
    </asp:PlaceHolder>
<script src="<%= ((GestionDeStock.SiteMaster)Master).RecursoVersionado("~/Scripts/GraficosPanel.js") %>"></script>
</asp:Content>
