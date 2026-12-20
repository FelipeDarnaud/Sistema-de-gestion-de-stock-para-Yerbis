using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using negocio.Acceso_a_datos;

namespace negocio.Servicios
{
    public class BackupService
    {
        private const string NombreBackup = "YerbisStock - copia desde la aplicacion";
        private readonly string carpeta;

        public BackupService(string carpeta)
        {
            this.carpeta = carpeta;
        }

        public void Crear()
        {
            Directory.CreateDirectory(carpeta);
            string archivo = string.Format(CultureInfo.InvariantCulture, "YerbisStock_{0:yyyyMMdd_HHmmss}_{1:N}.bak",
                DateTime.UtcNow, Guid.NewGuid());

            using (var datos = new AccesoDatos())
            {
                datos.setearConsulta(@"
DECLARE @base sysname = DB_NAME();
BACKUP DATABASE @base TO DISK = @ruta WITH COPY_ONLY, CHECKSUM, NAME = @nombre;");
                datos.setearParametro("@ruta", Path.Combine(carpeta, archivo));
                datos.setearParametro("@nombre", NombreBackup);
                datos.setearTiempoEspera(300);
                datos.ejecutarAccion();
            }
        }

        public List<RegistroBackup> Listar()
        {
            var historial = new List<RegistroBackup>();
            using (var datos = new AccesoDatos())
            {
                datos.setearConsulta(@"
SELECT b.backup_finish_date, m.physical_device_name, CONVERT(bigint, b.compressed_backup_size)
FROM msdb.dbo.backupset AS b
JOIN msdb.dbo.backupmediafamily AS m ON m.media_set_id = b.media_set_id
WHERE b.database_name = DB_NAME() AND b.type = 'D' AND b.is_copy_only = 1 AND b.name = @nombre
ORDER BY b.backup_finish_date DESC, b.backup_set_id DESC;");
                datos.setearParametro("@nombre", NombreBackup);
                datos.ejecutarLectura();
                while (datos.Lector.Read())
                {
                    var archivo = new FileInfo(datos.Lector.GetString(1));
                    bool disponible = string.Equals(archivo.DirectoryName, carpeta, StringComparison.OrdinalIgnoreCase)
                        && archivo.Exists;
                    historial.Add(new RegistroBackup
                    {
                        Fecha = datos.Lector.GetDateTime(0),
                        Archivo = archivo.Name,
                        Bytes = disponible ? archivo.Length : datos.Lector.GetInt64(2),
                        Disponible = disponible
                    });
                }
            }
            return historial;
        }
    }

    public class RegistroBackup
    {
        public DateTime Fecha { get; set; }
        public string Archivo { get; set; }
        public long Bytes { get; set; }
        public bool Disponible { get; set; }
    }
}
