using dominio.Entidades.Ventas;
using negocio.Acceso_a_datos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace negocio.Repositorios.Ventas
{
    public class FormaPagoRepository
    {
        public List<FormaPago> Listar()
        {
            List<FormaPago> lista = new List<FormaPago>();

            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    "SELECT IdFormaPago, Nombre, Activo " +
                    "FROM FormasPago ORDER BY Nombre"
                );

                datos.ejecutarLectura();

                while (datos.Lector.Read())
                {
                    lista.Add(MapearFormaPago(datos.Lector));
                }
            }

            return lista;
        }

        public FormaPago ObtenerPorId(int id)
        {
            FormaPago formaPago = null;

            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    "SELECT IdFormaPago, Nombre, Activo " +
                    "FROM FormasPago WHERE IdFormaPago = @Id"
                );

                datos.setearParametro("@Id", id);
                datos.ejecutarLectura();

                if (datos.Lector.Read())
                {
                    formaPago = MapearFormaPago(datos.Lector);
                }
            }

            return formaPago;
        }

        public int Agregar(FormaPago formaPago)
        {
            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    "INSERT INTO FormasPago (Nombre) " +
                    "OUTPUT INSERTED.IdFormaPago " +
                    "VALUES (@Nombre)"
                );

                datos.setearParametro("@Nombre", formaPago.Nombre);

                return Convert.ToInt32(datos.ejecutarEscalar());
            }
        }

        public void Modificar(FormaPago formaPago)
        {
            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    "UPDATE FormasPago SET Nombre = @Nombre " +
                    "WHERE IdFormaPago = @Id"
                );

                datos.setearParametro("@Nombre", formaPago.Nombre);
                datos.setearParametro("@Id", formaPago.IdFormaPago);

                datos.ejecutarAccion();
            }
        }

        public void Desactivar(int id)
        {
            using (AccesoDatos datos = new AccesoDatos())
            {
                datos.setearConsulta(
                    "UPDATE FormasPago SET Activo = 0 " +
                    "WHERE IdFormaPago = @Id"
                );

                datos.setearParametro("@Id", id);
                datos.ejecutarAccion();
            }
        }

        private FormaPago MapearFormaPago(IDataReader lector)
        {
            FormaPago formaPago = new FormaPago();

            formaPago.IdFormaPago =
                Convert.ToInt32(lector["IdFormaPago"]);

            formaPago.Nombre =
                Convert.ToString(lector["Nombre"]);

            formaPago.Activo =
                Convert.ToBoolean(lector["Activo"]);

            return formaPago;
        }
    }
}
