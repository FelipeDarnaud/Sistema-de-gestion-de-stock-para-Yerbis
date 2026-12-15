using System;
using System.Collections.Generic;
using System.Linq;
using dominio.Entidades.Seguridad;
using negocio.Acceso_a_datos;

namespace negocio.Servicios.Seguridad
{
    public class GrupoUsuarioService
    {
        public List<Rol> ListarGrupos(int idUsuario)
        {
            var grupos = new List<Rol>();
            using (var datos = new AccesoDatos())
            {
                datos.setearConsulta(@"SELECT r.IdRol, r.Nombre, r.Descripcion, r.Activo
                    FROM dbo.UsuarioRol ur JOIN dbo.Roles r ON r.IdRol = ur.IdRol
                    WHERE ur.IdUsuario = @Id ORDER BY r.Nombre");
                datos.setearParametro("@Id", idUsuario);
                datos.ejecutarLectura();
                while (datos.Lector.Read())
                    grupos.Add(new Rol(Convert.ToInt32(datos.Lector["IdRol"]),
                        Convert.ToString(datos.Lector["Nombre"]), Convert.ToString(datos.Lector["Descripcion"]),
                        Convert.ToBoolean(datos.Lector["Activo"])));
            }
            return grupos;
        }

        public void AsignarGrupos(int idUsuario, IEnumerable<int> ids)
        {
            var grupos = ids.Distinct().ToArray();
            if (idUsuario <= 0 || grupos.Length == 0)
                throw new ArgumentException("Seleccioná al menos un grupo.");
            using (var datos = new AccesoDatos())
            {
                datos.setearConsulta(@"
                    DECLARE @Grupos TABLE (IdRol int PRIMARY KEY);
                    INSERT @Grupos SELECT CONVERT(int, value) FROM STRING_SPLIT(@Roles, ',');
                    IF EXISTS (SELECT 1 FROM @Grupos g LEFT JOIN dbo.Roles r WITH (HOLDLOCK)
                        ON r.IdRol = g.IdRol AND r.Activo = 1 WHERE r.IdRol IS NULL)
                        THROW 50201, N'Uno de los grupos ya no está activo.', 1;
                    DELETE FROM dbo.UsuarioRol WHERE IdUsuario = @Id;
                    INSERT dbo.UsuarioRol (IdUsuario,IdRol) SELECT @Id,IdRol FROM @Grupos;");
                datos.setearParametro("@Id", idUsuario);
                datos.setearParametro("@Roles", string.Join(",", grupos));
                datos.ejecutarAccion();
            }
        }

        public HashSet<string> ListarPermisos(int idUsuario)
        {
            var permisos = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            using (var datos = new AccesoDatos())
            {
                datos.setearConsulta(@"SELECT DISTINCT p.Nombre FROM dbo.UsuarioRol ur
                    JOIN dbo.Roles r ON r.IdRol = ur.IdRol AND r.Activo = 1
                    JOIN dbo.RolPermiso rp ON rp.IdRol = r.IdRol
                    JOIN dbo.Permisos p ON p.IdPermiso = rp.IdPermiso WHERE ur.IdUsuario = @Id");
                datos.setearParametro("@Id", idUsuario);
                datos.ejecutarLectura();
                while (datos.Lector.Read()) permisos.Add(Convert.ToString(datos.Lector["Nombre"]));
            }
            return permisos;
        }
    }
}
