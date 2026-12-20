using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace negocio.Acceso_a_datos
{
    public class AccesoDatos : IDisposable
    {
        private SqlConnection conexion;
        private SqlCommand comando;
        private SqlDataReader lector;

        public SqlDataReader Lector
        {
            get { return lector; }
        }

        // Constructor con la conexión que ya utilizabas
        public AccesoDatos()
            : this(ConfiguracionConexion.Instancia.Cadena)
        {
        }

        // Constructor que permite recibir otra cadena de conexión
        public AccesoDatos(string cadenaConexion)
        {
            conexion = new SqlConnection(cadenaConexion);

            comando = new SqlCommand();
            comando.Connection = conexion;
            comando.CommandType = CommandType.Text;
        }

        // Configurar la consulta SQL
        public void setearConsulta(string consulta)
        {
            comando.Parameters.Clear();
            comando.CommandText = consulta;
        }

        public void setearTiempoEspera(int segundos)
        {
            comando.CommandTimeout = segundos;
        }

        // Agregar parámetros
        public void setearParametro(string nombre, object valor)
        {
            comando.Parameters.AddWithValue(
                nombre,
                valor ?? DBNull.Value
            );
        }

        // Ejecutar una consulta SELECT
        public void ejecutarLectura()
        {
            if (conexion.State != ConnectionState.Open)
            {
                conexion.Open();
            }

            lector = comando.ExecuteReader();
        }

        // Ejecutar INSERT, UPDATE o DELETE
        public int ejecutarAccion()
        {
            try
            {
                if (conexion.State != ConnectionState.Open)
                {
                    conexion.Open();
                }

                return comando.ExecuteNonQuery();
            }
            finally
            {
                cerrarConexion();
                comando.Parameters.Clear();
            }
        }

        // Ejecutar consultas que devuelven un único valor
        public object ejecutarEscalar()
        {
            try
            {
                if (conexion.State != ConnectionState.Open)
                {
                    conexion.Open();
                }

                return comando.ExecuteScalar();
            }
            finally
            {
                cerrarConexion();
                comando.Parameters.Clear();
            }
        }

        // Cerrar lector y conexión
        public void cerrarConexion()
        {
            if (lector != null)
            {
                if (!lector.IsClosed)
                {
                    lector.Close();
                }

                lector.Dispose();
                lector = null;
            }

            if (conexion != null &&
                conexion.State != ConnectionState.Closed)
            {
                conexion.Close();
            }
        }

        // Liberar recursos
        public void Dispose()
        {
            cerrarConexion();

            if (comando != null)
            {
                comando.Dispose();
            }

            if (conexion != null)
            {
                conexion.Dispose();
            }
        }
    }
}
