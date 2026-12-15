<%@ Page Language="C#" MasterPageFile="~/Paginas/SiteMaster.master"
    AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="GestionDeStock.Default"
    Culture="es-AR" UICulture="es" %>

<asp:Content ID="Body" ContentPlaceHolderID="MainContent" runat="server">
    <div class="d-flex flex-wrap justify-content-between align-items-center gap-3 mb-4">
        <div>
            <h1 class="h3 fw-bold mb-1">Panel de stock</h1>
            <p class="text-secondary mb-0">Estado del inventario y actividad reciente.</p>
        </div>
        <a href='<%= ResolveUrl("~/Paginas/IngresoStock.aspx") %>' class="btn btn-success">
            Registrar ingreso
        </a>
    </div>

    <asp:Panel ID="pnlError" runat="server" Visible="false" CssClass="alert alert-warning" role="alert">
        No se pudo cargar el panel de stock. Volvé a cargar la página para reintentar.
    </asp:Panel>

    <asp:PlaceHolder ID="phResumen" runat="server" Visible="false">
        <div class="row row-cols-1 row-cols-sm-2 row-cols-xl-3 g-3 mb-4">
            <div class="col">
                <div class="card border-0 shadow-sm h-100">
                    <div class="card-body">
                        <div class="text-secondary mb-2">Productos activos</div>
                        <div class="h3 fw-bold mb-1 "><asp:Literal ID="litTotalProductos" runat="server" /></div>
                        <small class="text-secondary">Disponibles en el catálogo</small>
                    </div>
                </div>
            </div>
            <div class="col">
                <div class="card border-0 shadow-sm h-100">
                    <div class="card-body">
                        <div class="text-secondary mb-2">Stock bajo</div>
                        <div class="h3 fw-bold mb-1 text-warning-emphasis"><asp:Literal ID="litStockBajo" runat="server" /></div>
                        <small class="text-secondary">Con existencias, en el mínimo o por debajo</small>
                    </div>
                </div>
            </div>
            <div class="col">
                <div class="card border-0 shadow-sm h-100">
                    <div class="card-body">
                        <div class="text-secondary mb-2">Sin stock</div>
                        <div class="h3 fw-bold mb-1 text-danger"><asp:Literal ID="litSinStock" runat="server" /></div>
                        <small class="text-secondary">Productos activos con existencias agotadas</small>
                    </div>
                </div>
            </div>
            <div class="col">
                <div class="card border-0 shadow-sm h-100">
                    <div class="card-body">
                        <div class="text-secondary mb-2">Valor estimado del stock</div>
                        <div class="h3 fw-bold mb-1 "><asp:Literal ID="litValorStock" runat="server" /></div>
                        <small class="text-secondary">Existencias activas al costo actual</small>
                    </div>
                </div>
            </div>
            <div class="col">
                <div class="card border-0 shadow-sm h-100">
                    <div class="card-body">
                        <div class="text-secondary mb-2">Movimientos confirmados</div>
                        <div class="h3 fw-bold mb-1 "><asp:Literal ID="litMovimientosRecientes" runat="server" /></div>
                        <small class="text-secondary">Últimos siete días, incluido hoy</small>
                    </div>
                </div>
            </div>
            <div class="col">
                <div class="card border-0 shadow-sm h-100">
                    <div class="card-body">
                        <div class="text-secondary mb-2">Proveedores activos</div>
                        <div class="h3 fw-bold mb-1 "><asp:Literal ID="litProveedores" runat="server" /></div>
                        <small class="text-secondary">Disponibles para registrar ingresos</small>
                    </div>
                </div>
            </div>
        </div>

        <section class="card border-0 shadow-sm mb-4">
            <div class="card-body">
                <div class="d-flex flex-wrap justify-content-between align-items-start gap-2 mb-3">
                    <div>
                        <h2 class="h5 fw-bold mb-1">Prioridades de reposición</h2>
                        <p class="text-secondary mb-0">Hasta cinco productos activos. Primero aparecen los que no tienen stock.</p>
                    </div>
                    <a href='<%= ResolveUrl("~/Paginas/Productos.aspx") %>' class="btn btn-outline-secondary btn-sm">
                        Ver productos
                    </a>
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
                    <h2 class="h5 fw-bold mb-1">Últimos movimientos confirmados</h2>
                    <a href='<%= ResolveUrl("~/Paginas/Movimientos.aspx") %>' class="btn btn-outline-secondary btn-sm">
                        Ver historial de stock
                    </a>
                </div>
                <div class="table-responsive">
                    <asp:GridView ID="gvMovimientos" runat="server" AutoGenerateColumns="false"
                        CssClass="table table-hover align-middle mb-0" GridLines="None"
                        EmptyDataText="Todavía no hay movimientos confirmados.">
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
</asp:Content>
