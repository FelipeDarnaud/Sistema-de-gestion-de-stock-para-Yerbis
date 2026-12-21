using System;

namespace negocio.Servicios.Administracion
{
    public class RegistroBackup
    {
        public DateTime Fecha { get; set; }
        public string Archivo { get; set; }
        public long Bytes { get; set; }
        public bool Disponible { get; set; }
    }
}
