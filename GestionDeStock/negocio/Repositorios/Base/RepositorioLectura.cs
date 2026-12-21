using System.Collections.Generic;
using System.Data;
using negocio.Acceso_a_datos;

namespace negocio.Repositorios.Base
{
    // Template Method: fija los pasos de consulta y lectura. Cada catalogo
    // define sus columnas, su tabla y como convertir una fila en su entidad.
    public abstract class RepositorioLectura<T> where T : class
    {
        protected abstract string ConsultaBase { get; }
        protected abstract string ColumnaId { get; }
        protected abstract T Mapear(IDataRecord registro);

        public List<T> Listar()
        {
            var lista = new List<T>();
            using (var datos = new AccesoDatos())
            {
                datos.setearConsulta(ConsultaBase + " ORDER BY Nombre");
                datos.ejecutarLectura();
                while (datos.Lector.Read())
                    lista.Add(Mapear(datos.Lector));
            }
            return lista;
        }

        public T ObtenerPorId(int id)
        {
            using (var datos = new AccesoDatos())
            {
                datos.setearConsulta(ConsultaBase + " WHERE " + ColumnaId + " = @Id");
                datos.setearParametro("@Id", id);
                datos.ejecutarLectura();
                return datos.Lector.Read() ? Mapear(datos.Lector) : null;
            }
        }
    }
}
