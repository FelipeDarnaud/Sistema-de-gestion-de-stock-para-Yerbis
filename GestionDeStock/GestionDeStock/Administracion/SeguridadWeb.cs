using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Security;
using dominio.Entidades.Auditoria;
using dominio.Entidades.Seguridad;
using negocio.Servicios.Auditoria;
using negocio.Servicios.Seguridad;

namespace GestionDeStock
{
    public static class SeguridadWeb
    {
        public const string Admin = "Admin";
        public const string RutaAccesoLimitado = "~/Administracion/AccesoLimitado.aspx";
        private const string Temporal = "temporal$";
        public static Usuario UsuarioActual { get { return HttpContext.Current.Items["UsuarioActual"] as Usuario; } }
        public static bool EsAdmin { get { return (bool?)HttpContext.Current.Items["EsAdmin"] == true; } }
        public static bool PuedeStock { get { return TienePermiso("STOCK"); } }
        public static bool PuedeVentas { get { return TienePermiso("VENTAS"); } }
        public static bool PuedeAgregarProductos => PuedeStock && TienePermiso("AGREGAR_PRODUCTOS_STOCK");
        public static bool PuedeAgregarProveedores => PuedeStock && TienePermiso("AGREGAR_PROVEEDORES_STOCK");
        public static bool PuedeEditarProductos => PuedeStock && TienePermiso("EDITAR_PRODUCTOS_STOCK");
        public static bool PuedeEditarProveedores => PuedeStock && TienePermiso("EDITAR_PROVEEDORES_STOCK");
        public static bool PuedeActivarProductos => PuedeStock && TienePermiso("ACTIVAR_PRODUCTOS_STOCK");
        public static bool PuedeActivarProveedores => PuedeStock && TienePermiso("ACTIVAR_PROVEEDORES_STOCK");
        public static bool PuedeDesactivarProductos => PuedeStock && TienePermiso("DESACTIVAR_PRODUCTOS_STOCK");
        public static bool PuedeDesactivarProveedores => PuedeStock && TienePermiso("DESACTIVAR_PROVEEDORES_STOCK");
        public static bool PuedeSumarInventario => PuedeStock && TienePermiso("SUMAR_INVENTARIO_STOCK");
        public static bool PuedeDescontarInventario => PuedeStock && TienePermiso("DESCONTAR_INVENTARIO_STOCK");
        public static bool PuedeConfirmarIngresosPendientes => PuedeStock && TienePermiso("CONFIRMAR_INGRESOS_PENDIENTES_STOCK");
        public static bool PuedeRegistrarIngresos => PuedeStock && TienePermiso("REGISTRAR_INGRESOS_STOCK");
        public static bool PuedeRegistrarVentas => PuedeVentas && TienePermiso("REGISTRAR_VENTAS");
        public static bool PuedeAgregarClientes => PuedeRegistrarVentas && TienePermiso("AGREGAR_CLIENTES_VENTAS");
        public static bool PuedeExportarVentas => PuedeVentas && TienePermiso("EXPORTAR_HISTORIAL_VENTAS");

        private static bool TienePermiso(string codigo)
        {
            var permisos = HttpContext.Current.Items["Permisos"] as System.Collections.Generic.HashSet<string>;
            return EsAdmin || (permisos != null && permisos.Contains(codigo));
        }

        public static string RolPermitido(Usuario usuario)
        {
            if (usuario == null || !usuario.Activo) return null;
            var grupos = new GrupoUsuarioService().ListarGrupos(usuario.IdUsuario).Where(r => r.Activo).ToList();
            if (grupos.Any(r => string.Equals(r.Nombre, Admin, StringComparison.OrdinalIgnoreCase))) return Admin;
            return grupos.Count > 0 ? "Usuario" : null;
        }

        public static void CargarIdentidad(Usuario usuario, string rol)
        {
            var contexto = HttpContext.Current;
            contexto.Items["UsuarioActual"] = usuario;
            contexto.Items["EsAdmin"] = rol == Admin;
            contexto.Items["Permisos"] = new GrupoUsuarioService().ListarPermisos(usuario.IdUsuario);
        }

        public static bool RequiereCambio(Usuario usuario)
        {
            return (usuario?.PasswordHash ?? "").StartsWith(Temporal, StringComparison.Ordinal);
        }

        public static string CrearClaveTemporal(out string hash)
        {
            var bytes = new byte[18];
            using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(bytes);
            string clave = Convert.ToBase64String(bytes).Replace('+', '-').Replace('/', '_');
            hash = Temporal + DateTime.UtcNow.AddHours(24).Ticks + "$" + GenerarHash(clave);
            return clave;
        }

        public static string GenerarHash(string password)
        {
            if (password == null || password.Length < 12 || password.Length > 128)
                throw new ArgumentException("La contraseña debe tener entre 12 y 128 caracteres.");

            var sal = new byte[16];
            using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(sal);
            using (var pbkdf = new Rfc2898DeriveBytes(password, sal, 600000, HashAlgorithmName.SHA256))
                return "pbkdf2-sha256$" + Convert.ToBase64String(sal) + "$" + Convert.ToBase64String(pbkdf.GetBytes(32));
        }

        public static bool VerificarPassword(string password, string hash)
        {
            if (password == null || password.Length > 128) return false;
            hash = hash ?? "";
            if (hash.StartsWith(Temporal, StringComparison.Ordinal))
            {
                int separador = hash.IndexOf('$', Temporal.Length);
                if (separador < 0 || !long.TryParse(hash.Substring(Temporal.Length, separador - Temporal.Length), out long vence)
                    || DateTime.UtcNow.Ticks >= vence) return false;
                hash = hash.Substring(separador + 1);
            }
            string[] partes = hash.Split('$');
            bool formato = partes.Length == 3 && partes[0] == "pbkdf2-sha256";
            try
            {
                // Hace el mismo trabajo aunque el usuario no exista.
                byte[] sal = formato ? Convert.FromBase64String(partes[1]) : new byte[16];
                byte[] esperado = formato ? Convert.FromBase64String(partes[2]) : new byte[32];
                if (sal.Length != 16 || esperado.Length != 32) return false;
                using (var pbkdf = new Rfc2898DeriveBytes(password, sal, 600000, HashAlgorithmName.SHA256))
                {
                    byte[] actual = pbkdf.GetBytes(32);
                    int diferencia = 0;
                    for (int i = 0; i < actual.Length; i++) diferencia |= actual[i] ^ esperado[i];
                    return formato && diferencia == 0;
                }
            }
            catch (FormatException) { return false; }
        }

        public static string HuellaCredencial(Usuario usuario)
        {
            using (var sha = SHA256.Create())
                return Convert.ToBase64String(sha.ComputeHash(Encoding.UTF8.GetBytes(usuario.PasswordHash ?? "")));
        }

        public static void IniciarSesion(Usuario usuario)
        {
            var contexto = HttpContext.Current;
            var cookie = FormsAuthentication.GetAuthCookie(usuario.IdUsuario.ToString(), false);
            var original = FormsAuthentication.Decrypt(cookie.Value);
            var ticket = new FormsAuthenticationTicket(original.Version, original.Name, original.IssueDate,
                original.Expiration, false, HuellaCredencial(usuario), original.CookiePath);
            cookie.Value = FormsAuthentication.Encrypt(ticket);
            cookie.Secure = contexto.Request.IsSecureConnection;
            cookie.SameSite = SameSiteMode.Lax;
            contexto.Response.Cookies.Set(cookie);
        }

        public static void Auditar(int? usuario, string tipo, bool exito)
        {
            new AuditoriaAccesoService().RegistrarAcceso(new AuditoriaAcceso
            {
                IdUsuario = usuario, TipoAcceso = tipo, Resultado = exito ? "Exitoso" : "Fallido"
            });
        }

        public static string Inicio()
        {
            if (RequiereCambio(UsuarioActual)) return "~/Administracion/CambiarClave.aspx";
            if (PuedeStock) return "~/Paginas/Default.aspx";
            if (PuedeVentas) return "~/Ventas/Default.aspx";
            return RutaAccesoLimitado;
        }
    }
}
