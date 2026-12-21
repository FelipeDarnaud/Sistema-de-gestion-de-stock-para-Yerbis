<%@ Page Language="C#" MasterPageFile="~/Paginas/SiteMaster.master" Culture="es-AR" %>
<%@ Import Namespace="GestionDeStock" %>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <div class="card border-0 shadow-sm">
        <div class="card-body">
            <h1 class="h3 mb-3">Acceso limitado</h1>
            <% if (SeguridadWeb.InicioStock() != null || SeguridadWeb.InicioVentas() != null) { %>
                <p>Tu cuenta no tiene permiso para abrir la página solicitada.</p>
                <a class="btn btn-success" href="<%= ResolveUrl(SeguridadWeb.Inicio()) %>">Ir al módulo disponible</a>
            <% } else { %>
                <p class="mb-0">Tu cuenta no tiene acceso a Stock ni a Ventas. Si necesitás entrar a un módulo, pedile acceso al administrador.</p>
            <% } %>
        </div>
    </div>
</asp:Content>
