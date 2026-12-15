using dominio.Entidades.Auditoria;
using negocio.Acceso_a_datos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace negocio.Repositorios.Auditoria
{
    public class AuditoriaRepository<T> where T : AuditoriaBase, new()
    {
        private readonly string tabla;

        private static readonly string[] TablasPermitidas =
        {
            "dbo.AuditoriaUsuarios",
            "dbo.AuditoriaRoles",
            "dbo.AuditoriaProductos",
            "dbo.AuditoriaCategorias",
            "dbo.AuditoriaProveedores",
            "dbo.AuditoriaIngresosMercaderia",
            "dbo.AuditoriaMovimientosStock",
            "dbo.AuditoriaClientes",
            "dbo.AuditoriaVentas",
            "dbo.AuditoriaDetalleVentas"
        };

        public AuditoriaRepository(string tabla)
        {
            if (string.IsNullOrWhiteSpace(tabla))
                throw new ArgumentException("Debe indicar una tabla de auditoría.");

            bool tablaValida = false;

            foreach (string nombreTabla in TablasPermitidas)
            {
                if (nombreTabla == tabla)
                {
                    tablaValida = true;
                    break;
                }
            }

            if (!tablaValida)
                throw new ArgumentException("La tabla de auditoría indicada no está permitida.");

            this.tabla = tabla;
        }

        public List<T> ListarTodos()
        {
            List<T> lista = new List<T>();

            string consulta = @"
                SELECT IdAuditoria, IdRegistroAfectado, IdUsuario,
                       Accion, FechaHora, ValoresAnteriores,
                       ValoresNuevos, Observaciones
                FROM " + tabla + @"
                ORDER BY FechaHora DESC, IdAuditoria DESC";

            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(consulta);
                datos.ejecutarLectura();

                while (datos.Lector.Read())
                {
                    lista.Add(Mapear(datos.Lector));
                }
            }

            return lista;
        }

        public List<T> ListarPorRegistroAfectado(int idRegistro)
        {
            List<T> lista = new List<T>();

            string consulta = @"
                SELECT IdAuditoria, IdRegistroAfectado, IdUsuario,
                       Accion, FechaHora, ValoresAnteriores,
                       ValoresNuevos, Observaciones
                FROM " + tabla + @"
                WHERE IdRegistroAfectado = @IdRegistro
                ORDER BY FechaHora DESC, IdAuditoria DESC";

            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(consulta);
                datos.setearParametro("@IdRegistro", idRegistro);
                datos.ejecutarLectura();

                while (datos.Lector.Read())
                {
                    lista.Add(Mapear(datos.Lector));
                }
            }

            return lista;
        }

        public List<T> ListarPorUsuario(int idUsuario)
        {
            List<T> lista = new List<T>();

            string consulta = @"
                SELECT IdAuditoria, IdRegistroAfectado, IdUsuario,
                       Accion, FechaHora, ValoresAnteriores,
                       ValoresNuevos, Observaciones
                FROM " + tabla + @"
                WHERE IdUsuario = @IdUsuario
                ORDER BY FechaHora DESC, IdAuditoria DESC";

            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(consulta);
                datos.setearParametro("@IdUsuario", idUsuario);
                datos.ejecutarLectura();

                while (datos.Lector.Read())
                {
                    lista.Add(Mapear(datos.Lector));
                }
            }

            return lista;
        }

        public long Agregar(T auditoria)
        {
            string consulta = @"
                INSERT INTO " + tabla + @"
                (
                    IdRegistroAfectado,
                    IdUsuario,
                    Accion,
                    ValoresAnteriores,
                    ValoresNuevos,
                    Observaciones
                )
                VALUES
                (
                    @IdRegistroAfectado,
                    @IdUsuario,
                    @Accion,
                    @ValoresAnteriores,
                    @ValoresNuevos,
                    @Observaciones
                );

                SELECT CAST(SCOPE_IDENTITY() AS BIGINT);";

            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(consulta);

                datos.setearParametro("@IdRegistroAfectado", auditoria.IdRegistroAfectado);
                datos.setearParametro("@IdUsuario",
                    (object)auditoria.IdUsuario ?? DBNull.Value);
                datos.setearParametro("@Accion", auditoria.Accion);
                datos.setearParametro("@ValoresAnteriores",
                    (object)auditoria.ValoresAnteriores ?? DBNull.Value);
                datos.setearParametro("@ValoresNuevos",
                    (object)auditoria.ValoresNuevos ?? DBNull.Value);
                datos.setearParametro("@Observaciones",
                    (object)auditoria.Observaciones ?? DBNull.Value);

                object resultado = datos.ejecutarEscalar();

                long idGenerado = Convert.ToInt64(resultado);
                auditoria.IdAuditoria = idGenerado;

                return idGenerado;
            }
        }

        private T Mapear(IDataRecord registro)
        {
            T auditoria = new T();

            auditoria.IdAuditoria =
                Convert.ToInt64(registro["IdAuditoria"]);

            auditoria.IdRegistroAfectado =
                Convert.ToInt32(registro["IdRegistroAfectado"]);

            auditoria.IdUsuario =
                registro["IdUsuario"] == DBNull.Value
                    ? (int?)null
                    : Convert.ToInt32(registro["IdUsuario"]);

            auditoria.Accion =
                Convert.ToString(registro["Accion"]);

            auditoria.FechaHora =
                Convert.ToDateTime(registro["FechaHora"]);

            auditoria.ValoresAnteriores =
                registro["ValoresAnteriores"] == DBNull.Value
                    ? null
                    : Convert.ToString(registro["ValoresAnteriores"]);

            auditoria.ValoresNuevos =
                registro["ValoresNuevos"] == DBNull.Value
                    ? null
                    : Convert.ToString(registro["ValoresNuevos"]);

            auditoria.Observaciones =
                registro["Observaciones"] == DBNull.Value
                    ? null
                    : Convert.ToString(registro["Observaciones"]);

            return auditoria;
        }
    }
}
