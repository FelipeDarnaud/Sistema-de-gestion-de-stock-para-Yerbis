using System;

namespace negocio.Acceso_a_datos
{
    // Singleton: todos los repositorios usan la misma configuracion de conexion.
    internal sealed class ConfiguracionConexion
    {
        internal static ConfiguracionConexion Instancia { get; } = new ConfiguracionConexion();

        private ConfiguracionConexion() { }

        // Cada AccesoDatos abre y libera su propia conexion SQL.
        internal string Cadena => Environment.GetEnvironmentVariable("YERBIS_SQL_CONNECTION")
            ?? @"Server=.\SQLEXPRESS;Database=YerbisStock;Integrated Security=True";
    }
}
