using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI.WebControls;

namespace GestionDeStock
{
    internal static class IndicadoresPanel
    {
        public static void Inicializar(TextBox desde, TextBox hasta)
        {
            DateTime hoy = DateTime.Today;
            desde.Text = hoy.AddDays(-29).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            hasta.Text = hoy.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        }

        public static void LeerPeriodo(TextBox desde, TextBox hasta, out DateTime inicio, out DateTime fin)
        {
            if (!DateTime.TryParseExact(desde.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out inicio)
                || !DateTime.TryParseExact(hasta.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out fin)
                || inicio > fin)
                throw new ArgumentException("Elegí dos fechas válidas. La fecha desde tiene que ser anterior o igual a la fecha hasta.");
        }

        public static Serie SerieDe(string nombre, string formato, IEnumerable<KeyValuePair<string, decimal>> datos)
        {
            return new Serie(nombre, formato, datos);
        }

        public static string Grafico(string id, string titulo, string subtitulo, string modo, params Serie[] series)
        {
            var html = new StringBuilder();
            html.Append("<section class=\"grafico-panel\" data-grafico=\"").Append(Attr(id))
                .Append("\" data-modo=\"").Append(Attr(modo)).Append("\"><header class=\"grafico-encabezado\"><div><h2>")
                .Append(Encode(titulo)).Append("</h2><p>").Append(Encode(subtitulo)).Append("</p></div>");
            if (series.Length > 1)
            {
                html.Append("<label class=\"grafico-serie\">Dato<select class=\"form-select form-select-sm\" data-serie>");
                foreach (var serie in series) html.Append("<option>").Append(Encode(serie.Nombre)).Append("</option>");
                html.Append("</select></label>");
            }
            html.Append("</header><div class=\"grafico-selector\" role=\"group\" aria-label=\"Tipo de gráfico\">");
            foreach (var tipo in new[] { "Torta", "Barras", "Columnas", "Números" })
                html.Append("<button type=\"button\" aria-pressed=\"false\" data-vista=\"")
                    .Append(Attr(tipo)).Append("\">").Append(Encode(tipo)).Append("</button>");
            html.Append("</div><div class=\"grafico-lienzo\" data-lienzo></div>");
            for (int i = 0; i < series.Length; i++)
            {
                var serie = series[i];
                html.Append("<ul class=\"grafico-datos list-unstyled\" data-datos")
                    .Append(i == 0 ? "" : " hidden").Append(">");
                foreach (var dato in serie.Datos)
                {
                    html.Append("<li data-valor=\"").Append(dato.Value.ToString(CultureInfo.InvariantCulture))
                        .Append("\"><span>").Append(Encode(dato.Key)).Append("</span><strong>")
                        .Append(Encode(dato.Value.ToString(serie.Formato))).Append("</strong></li>");
                }
                if (serie.Datos.Count == 0) html.Append("<li class=\"text-secondary\">No hay datos para este período.</li>");
                html.Append("</ul>");
            }
            return html.Append("</section>").ToString();
        }

        private static string Encode(string texto) { return HttpUtility.HtmlEncode(texto); }
        private static string Attr(string texto) { return HttpUtility.HtmlAttributeEncode(texto); }

        internal sealed class Serie
        {
            public Serie(string nombre, string formato, IEnumerable<KeyValuePair<string, decimal>> datos)
            {
                Nombre = nombre;
                Formato = formato;
                Datos = datos.ToList();
            }
            public string Nombre { get; }
            public string Formato { get; }
            public IReadOnlyList<KeyValuePair<string, decimal>> Datos { get; }
        }
    }
}
