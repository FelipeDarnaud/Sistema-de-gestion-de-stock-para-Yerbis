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
    public class AuditoriaAccesoRepository
    {
        public List<AuditoriaAcceso> ListarTodos()
        {
            List<AuditoriaAcceso> lista = new List<AuditoriaAcceso>();

            string consulta = @"
                SELECT IdAuditoria, IdUsuario, TipoAcceso,
                       FechaHora, Resultado, Observaciones
                FROM dbo.AuditoriaAccesos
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

        public List<AuditoriaAcceso> ListarPorUsuario(int idUsuario)
        {
            List<AuditoriaAcceso> lista = new List<AuditoriaAcceso>();

            string consulta = @"
                SELECT IdAuditoria, IdUsuario, TipoAcceso,
                       FechaHora, Resultado, Observaciones
                FROM dbo.AuditoriaAccesos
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

        public List<AuditoriaAcceso> ListarPorTipo(string tipoAcceso)
        {
            List<AuditoriaAcceso> lista = new List<AuditoriaAcceso>();

            string consulta = @"
                SELECT IdAuditoria, IdUsuario, TipoAcceso,
                       FechaHora, Resultado, Observaciones
                FROM dbo.AuditoriaAccesos
                WHERE TipoAcceso = @TipoAcceso
                ORDER BY FechaHora DESC, IdAuditoria DESC";

            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(consulta);
                datos.setearParametro("@TipoAcceso", tipoAcceso);
                datos.ejecutarLectura();

                while (datos.Lector.Read())
                {
                    lista.Add(Mapear(datos.Lector));
                }
            }

            return lista;
        }

        public List<AuditoriaAcceso> ListarPorResultado(string resultado)
        {
            List<AuditoriaAcceso> lista = new List<AuditoriaAcceso>();

            string consulta = @"
                SELECT IdAuditoria, IdUsuario, TipoAcceso,
                       FechaHora, Resultado, Observaciones
                FROM dbo.AuditoriaAccesos
                WHERE Resultado = @Resultado
                ORDER BY FechaHora DESC, IdAuditoria DESC";

            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(consulta);
                datos.setearParametro("@Resultado", resultado);
                datos.ejecutarLectura();

                while (datos.Lector.Read())
                {
                    lista.Add(Mapear(datos.Lector));
                }
            }

            return lista;
        }

        public long Agregar(AuditoriaAcceso auditoria)
        {
            string consulta = @"
                INSERT INTO dbo.AuditoriaAccesos
                (
                    IdUsuario,
                    TipoAcceso,
                    Resultado,
                    Observaciones
                )
                VALUES
                (
                    @IdUsuario,
                    @TipoAcceso,
                    @Resultado,
                    @Observaciones
                );

                SELECT CAST(SCOPE_IDENTITY() AS BIGINT);";

            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(consulta);

                datos.setearParametro("@IdUsuario",
                    (object)auditoria.IdUsuario ?? DBNull.Value);

                datos.setearParametro("@TipoAcceso", auditoria.TipoAcceso);
                datos.setearParametro("@Resultado", auditoria.Resultado);

                datos.setearParametro("@Observaciones",
                    (object)auditoria.Observaciones ?? DBNull.Value);

                object resultado = datos.ejecutarEscalar();

                long idGenerado = Convert.ToInt64(resultado);
                auditoria.IdAuditoria = idGenerado;

                return idGenerado;
            }
        }

        private AuditoriaAcceso Mapear(IDataRecord registro)
        {
            AuditoriaAcceso auditoria = new AuditoriaAcceso();

            auditoria.IdAuditoria =
                Convert.ToInt64(registro["IdAuditoria"]);

            auditoria.IdUsuario =
                registro["IdUsuario"] == DBNull.Value
                    ? (int?)null
                    : Convert.ToInt32(registro["IdUsuario"]);

            auditoria.TipoAcceso =
                Convert.ToString(registro["TipoAcceso"]);

            auditoria.FechaHora =
                Convert.ToDateTime(registro["FechaHora"]);

            auditoria.Resultado =
                Convert.ToString(registro["Resultado"]);

            auditoria.Observaciones =
                registro["Observaciones"] == DBNull.Value
                    ? null
                    : Convert.ToString(registro["Observaciones"]);

            return auditoria;
        }
    }
}
