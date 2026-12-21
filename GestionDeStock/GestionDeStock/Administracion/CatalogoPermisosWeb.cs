using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using dominio.Entidades.Seguridad;

namespace GestionDeStock
{
    public static class CatalogoPermisosWeb
    {
        private sealed class Area
        {
            public readonly string Nombre;
            public readonly string Acceso;
            public readonly string[] Codigos;

            public Area(string nombre, string acceso, params string[] codigos)
            {
                Nombre = nombre;
                Acceso = acceso;
                Codigos = codigos;
            }
        }

        private sealed class Modulo
        {
            public readonly string Nombre;
            public readonly string Acceso;
            public readonly Area[] Areas;

            public Modulo(string nombre, string acceso, params Area[] areas)
            {
                Nombre = nombre;
                Acceso = acceso;
                Areas = areas;
            }
        }

        private static readonly Modulo[] Modulos =
        {
            new Modulo("Stock", "STOCK",
                new Area("Dashboard", "VER_DASHBOARD_STOCK", "VER_DASHBOARD_STOCK"),
                new Area("Productos", "VER_PRODUCTOS_STOCK", "VER_PRODUCTOS_STOCK", "AGREGAR_PRODUCTOS_STOCK", "EDITAR_PRODUCTOS_STOCK", "ACTIVAR_PRODUCTOS_STOCK", "DESACTIVAR_PRODUCTOS_STOCK"),
                new Area("Movimientos", "VER_MOVIMIENTOS_STOCK", "VER_MOVIMIENTOS_STOCK", "VER_DETALLE_MOVIMIENTOS_STOCK"),
                new Area("Ingreso de mercadería", "VER_INGRESOS_STOCK", "VER_INGRESOS_STOCK", "REGISTRAR_INGRESOS_STOCK", "SUMAR_INVENTARIO_STOCK", "DESCONTAR_INVENTARIO_STOCK"),
                new Area("Pedidos", "VER_PEDIDOS_STOCK", "VER_PEDIDOS_STOCK", "VER_DETALLE_PEDIDOS_STOCK", "EDITAR_PEDIDOS_STOCK", "CANCELAR_PEDIDOS_STOCK", "CONFIRMAR_INGRESOS_PENDIENTES_STOCK"),
                new Area("Proveedores", "VER_PROVEEDORES_STOCK", "VER_PROVEEDORES_STOCK", "AGREGAR_PROVEEDORES_STOCK", "EDITAR_PROVEEDORES_STOCK", "ACTIVAR_PROVEEDORES_STOCK", "DESACTIVAR_PROVEEDORES_STOCK")),
            new Modulo("Ventas", "VENTAS",
                new Area("Dashboard", "VER_DASHBOARD_VENTAS", "VER_DASHBOARD_VENTAS"),
                new Area("Registrar venta", "", "REGISTRAR_VENTAS", "AGREGAR_CLIENTES_VENTAS"),
                new Area("Pedidos", "VER_PEDIDOS_VENTAS", "VER_PEDIDOS_VENTAS", "VER_DETALLE_PEDIDOS_VENTAS", "EDITAR_PEDIDOS_VENTAS", "COBRAR_PEDIDOS_VENTAS", "ARMAR_PEDIDOS_VENTAS", "ARMAR_FALTANTE_VENTAS", "ENTREGAR_PEDIDOS_VENTAS", "CANCELAR_PEDIDOS_VENTAS"),
                new Area("Historial", "VER_HISTORIAL_VENTAS", "VER_HISTORIAL_VENTAS", "VER_DETALLE_HISTORIAL_VENTAS", "EXPORTAR_HISTORIAL_VENTAS")),
        };

        private static readonly HashSet<string> Reemplazados = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "AGREGAR_CATALOGO_STOCK", "EDITAR_CATALOGO_STOCK",
            "ACTIVAR_DESACTIVAR_STOCK", "AJUSTAR_INVENTARIO_STOCK"
        };

        public static bool Editable(Permiso permiso) { return !Reemplazados.Contains(permiso.Nombre); }

        private static IEnumerable<string> Codigos(Modulo modulo)
        {
            return new[] { modulo.Acceso }.Concat(modulo.Areas.SelectMany(a => a.Codigos));
        }

        public static string Resumen(IEnumerable<Permiso> catalogo, IEnumerable<Permiso> asignados)
        {
            var disponibles = new HashSet<string>(catalogo.Where(Editable).Select(p => p.Nombre), StringComparer.OrdinalIgnoreCase);
            var activos = new HashSet<string>(asignados.Where(Editable).Select(p => p.Nombre), StringComparer.OrdinalIgnoreCase);
            var html = new StringBuilder("<div class=\"permisos-resumen\">");
            foreach (var modulo in Modulos)
            {
                var codigos = Codigos(modulo).Where(disponibles.Contains).ToList();
                int cantidad = codigos.Count(activos.Contains);
                html.Append("<span class=\"permisos-chip ");
                html.Append(!activos.Contains(modulo.Acceso) ? "permisos-chip--inactivo" : cantidad == codigos.Count ? "permisos-chip--completo" : "permisos-chip--parcial");
                html.Append("\"><strong>").Append(Encode(modulo.Nombre)).Append("</strong><span>")
                    .Append(!activos.Contains(modulo.Acceso) ? "Sin acceso" : cantidad + "/" + codigos.Count).Append("</span></span>");
            }
            int extras = activos.Count(c => !Modulos.Any(m => Codigos(m).Contains(c)));
            if (extras > 0) html.Append("<span class=\"permisos-chip\">Otros <strong>").Append(extras).Append("</strong></span>");
            return html.Append("</div>").ToString();
        }

        public static string Arbol(IEnumerable<Permiso> catalogo, ISet<int> seleccion)
        {
            var permisos = catalogo.Where(Editable).ToDictionary(p => p.Nombre, StringComparer.OrdinalIgnoreCase);
            var html = new StringBuilder("<div class=\"permisos-arbol\" data-permisos>");
            html.Append("<label class=\"permisos-todos permisos-todos--general\"><input type=\"checkbox\" class=\"form-check-input\" data-todos-global /> Seleccionar todos los permisos</label>");
            foreach (var modulo in Modulos)
            {
                if (!permisos.ContainsKey(modulo.Acceso)) continue;
                AbrirRama(html, modulo.Nombre, true, modulo.Acceso);
                Casilla(html, permisos[modulo.Acceso], seleccion, "Acceder a " + modulo.Nombre, "");
                foreach (var area in modulo.Areas)
                {
                    var hojas = area.Codigos.Where(permisos.ContainsKey).Select(c => permisos[c]).ToList();
                    if (hojas.Count == 0) continue;
                    AbrirRama(html, area.Nombre, false, area.Acceso);
                    foreach (var permiso in hojas)
                        Casilla(html, permiso, seleccion, permiso.Descripcion ?? permiso.Nombre,
                            Dependencias(modulo, area, permiso.Nombre));
                    html.Append("</div></details>");
                }
                html.Append("</div></details>");
            }
            var extras = permisos.Values.Where(p => !Modulos.Any(m => Codigos(m).Contains(p.Nombre))).ToList();
            if (extras.Count > 0)
            {
                AbrirRama(html, "Otros permisos", true, "");
                foreach (var permiso in extras) Casilla(html, permiso, seleccion, permiso.Descripcion ?? permiso.Nombre, "");
                html.Append("</div></details>");
            }
            return html.Append("</div>").ToString();
        }

        private static string Dependencias(Modulo modulo, Area area, string codigo)
        {
            string basicas = codigo == area.Acceso ? modulo.Acceso : modulo.Acceso + " " + area.Acceso;
            switch (codigo)
            {
                case "EDITAR_PEDIDOS_STOCK": return basicas + " VER_INGRESOS_STOCK";
                case "ARMAR_FALTANTE_VENTAS": return basicas + " ARMAR_PEDIDOS_VENTAS";
                case "AGREGAR_CLIENTES_VENTAS": return basicas + " REGISTRAR_VENTAS";
                default: return basicas;
            }
        }

        private static void AbrirRama(StringBuilder html, string nombre, bool modulo, string acceso)
        {
            html.Append("<details class=\"permisos-rama ")
                .Append(modulo ? "permisos-rama--modulo" : "permisos-rama--area").Append("\" data-rama data-acceso=\"")
                .Append(Attr(acceso)).Append("\"><summary><span>").Append(Encode(nombre))
                .Append("</span><small data-conteo></small></summary><div class=\"permisos-contenido\">")
                .Append("<label class=\"permisos-todos\"><input type=\"checkbox\" class=\"form-check-input\" data-todos /> Seleccionar todo en ")
                .Append(Encode(nombre)).Append("</label>");
        }

        private static void Casilla(StringBuilder html, Permiso permiso, ISet<int> seleccion, string texto, string dependencias)
        {
            html.Append("<label class=\"permiso-hoja\"><input type=\"checkbox\" name=\"permisoGrupo\" class=\"form-check-input\" value=\"")
                .Append(permiso.IdPermiso).Append("\" data-permiso=\"").Append(Attr(permiso.Nombre))
                .Append("\" data-depende=\"").Append(Attr(dependencias.Trim())).Append("\"");
            if (seleccion.Contains(permiso.IdPermiso)) html.Append(" checked");
            html.Append(" /><span>").Append(Encode(texto)).Append("</span></label>");
        }

        private static string Encode(string s) { return HttpUtility.HtmlEncode(s); }
        private static string Attr(string s) { return HttpUtility.HtmlAttributeEncode(s); }
    }
}
