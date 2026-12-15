using dominio.Entidades.Auditoria;
using dominio.Entidades.Seguridad;
using negocio.Repositorios.Auditoria;
using negocio.Repositorios.Seguridad;
using negocio.Servicios.Auditoria;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace negocio.Servicios.Seguridad
{
    public class UsuarioService
    {
        private readonly UsuarioRepository repositorio;
        private readonly RolRepository rolRepository;
        private readonly AuditoriaService<AuditoriaUsuario> auditoriaService;

        public UsuarioService()
        {
            repositorio = new UsuarioRepository();
            rolRepository = new RolRepository();

            AuditoriaRepository<AuditoriaUsuario> auditoriaRepository =
                new AuditoriaRepository<AuditoriaUsuario>(
                    "dbo.AuditoriaUsuarios"
                );

            auditoriaService =
                new AuditoriaService<AuditoriaUsuario>(auditoriaRepository);
        }

        public List<Usuario> Listar()
        {
            return repositorio.Listar();
        }

        public Usuario ObtenerPorId(int id)
        {
            ValidarId(id);

            return repositorio.ObtenerPorId(id);
        }

        public Usuario ObtenerPorNombreUsuario(string nombreUsuario)
        {
            if (string.IsNullOrWhiteSpace(nombreUsuario))
                throw new ArgumentException(
                    "El nombre de usuario es obligatorio."
                );

            return repositorio.ObtenerPorNombreUsuario(
                nombreUsuario.Trim()
            );
        }

        // ALTA DE USUARIO

        public int Agregar(Usuario usuario)
        {
            return Agregar(usuario, null);
        }

        public int Agregar(Usuario usuario, int? idUsuarioResponsable)
        {
            ValidarUsuario(usuario, true);
            ValidarResponsable(idUsuarioResponsable);
            ValidarRol(usuario.IdRol);

            if (repositorio.ObtenerPorNombreUsuario(
                usuario.NombreUsuario) != null)
            {
                throw new Exception(
                    "El nombre de usuario ya está registrado."
                );
            }

            int idGenerado = repositorio.Agregar(usuario);

            RegistrarAuditoria(
                idGenerado,
                idUsuarioResponsable,
                "ALTA",
                null,
                ObtenerValoresUsuario(usuario),
                "Se registró un nuevo usuario."
            );

            return idGenerado;
        }

        // MODIFICACION DE USUARIO

        public void Modificar(Usuario usuario)
        {
            Modificar(usuario, null);
        }

        public void Modificar(
            Usuario usuario,
            int? idUsuarioResponsable)
        {
            ValidarUsuario(usuario, false);
            ValidarId(usuario.IdUsuario);
            ValidarResponsable(idUsuarioResponsable);
            ValidarRol(usuario.IdRol);

            Usuario existente =
                repositorio.ObtenerPorId(usuario.IdUsuario);

            if (existente == null)
                throw new Exception("El usuario no existe.");

            if (!existente.Activo)
                throw new Exception(
                    "No se puede modificar un usuario inactivo."
                );

            Usuario usuarioRepetido =
                repositorio.ObtenerPorNombreUsuario(
                    usuario.NombreUsuario
                );

            if (usuarioRepetido != null &&
                usuarioRepetido.IdUsuario != usuario.IdUsuario)
            {
                throw new Exception(
                    "El nombre de usuario ya está registrado."
                );
            }

            string valoresAnteriores =
                ObtenerValoresUsuario(existente);

            repositorio.Modificar(usuario);

            string valoresNuevos =
                ObtenerValoresUsuario(usuario);

            RegistrarAuditoria(
                usuario.IdUsuario,
                idUsuarioResponsable,
                "MODIFICACION",
                valoresAnteriores,
                valoresNuevos,
                "Se modificaron los datos del usuario."
            );
        }

        // CAMBIO DE CONTRASEÑA

        public void CambiarPasswordHash(
            int idUsuario,
            string passwordHash)
        {
            CambiarPasswordHash(idUsuario, passwordHash, null);
        }

        public void CambiarPasswordHash(
            int idUsuario,
            string passwordHash,
            int? idUsuarioResponsable)
        {
            ValidarId(idUsuario);
            ValidarResponsable(idUsuarioResponsable);

            if (string.IsNullOrWhiteSpace(passwordHash))
                throw new ArgumentException(
                    "La contraseña almacenada no puede estar vacía."
                );

            if (passwordHash.Length > 500)
                throw new ArgumentException(
                    "El hash supera el máximo permitido."
                );

            Usuario existente =
                repositorio.ObtenerPorId(idUsuario);

            if (existente == null)
                throw new Exception("El usuario no existe.");

            if (!existente.Activo)
                throw new Exception(
                    "No se puede cambiar la contraseña de un usuario inactivo."
                );

            repositorio.CambiarPasswordHash(
                idUsuario,
                passwordHash
            );

            RegistrarAuditoria(
                idUsuario,
                idUsuarioResponsable,
                "CAMBIO_PASSWORD",
                null,
                null,
                "Se modificó la contraseña del usuario. No se almacenó el hash en la auditoría."
            );
        }

        // DESACTIVACION DE USUARIO

        public void Desactivar(int id)
        {
            Desactivar(id, null);
        }

        public void Desactivar(
            int id,
            int? idUsuarioResponsable)
        {
            ValidarId(id);
            ValidarResponsable(idUsuarioResponsable);

            Usuario existente =
                repositorio.ObtenerPorId(id);

            if (existente == null)
                throw new Exception("El usuario no existe.");

            if (!existente.Activo)
                throw new Exception(
                    "El usuario ya se encuentra inactivo."
                );

            string valoresAnteriores =
                ObtenerValoresUsuario(existente);

            repositorio.Desactivar(id);

            existente.Activo = false;

            string valoresNuevos =
                ObtenerValoresUsuario(existente);

            RegistrarAuditoria(
                id,
                idUsuarioResponsable,
                "DESACTIVACION",
                valoresAnteriores,
                valoresNuevos,
                "Se desactivó el usuario."
            );
        }

        // REGISTRO DE AUDITORIA

        private void RegistrarAuditoria(
            int idRegistro,
            int? idUsuarioResponsable,
            string accion,
            string valoresAnteriores,
            string valoresNuevos,
            string observaciones)
        {
            AuditoriaUsuario auditoria =
                new AuditoriaUsuario();

            auditoria.IdRegistroAfectado = idRegistro;
            auditoria.IdUsuario = idUsuarioResponsable;
            auditoria.Accion = accion;
            auditoria.ValoresAnteriores = valoresAnteriores;
            auditoria.ValoresNuevos = valoresNuevos;
            auditoria.Observaciones = observaciones;

            auditoriaService.Agregar(auditoria);
        }

        // REPRESENTACION DE LOS DATOS AUDITADOS

        private string ObtenerValoresUsuario(Usuario usuario)
        {
            if (usuario == null)
                return null;

            StringBuilder json = new StringBuilder();

            json.Append("{");

            json.Append("\"Nombre\":");
            json.Append(ValorJson(usuario.Nombre));
            json.Append(",");

            json.Append("\"Apellido\":");
            json.Append(ValorJson(usuario.Apellido));
            json.Append(",");

            json.Append("\"NombreUsuario\":");
            json.Append(ValorJson(usuario.NombreUsuario));
            json.Append(",");

            json.Append("\"Email\":");
            json.Append(ValorJson(usuario.Email));
            json.Append(",");

            json.Append("\"IdRol\":");
            json.Append(usuario.IdRol);
            json.Append(",");

            json.Append("\"Activo\":");
            json.Append(usuario.Activo ? "true" : "false");

            json.Append("}");

            return json.ToString();
        }

        private string ValorJson(string valor)
        {
            if (valor == null)
                return "null";

            StringBuilder resultado = new StringBuilder();

            resultado.Append("\"");

            foreach (char caracter in valor)
            {
                switch (caracter)
                {
                    case '"':
                        resultado.Append("\\\"");
                        break;

                    case '\\':
                        resultado.Append("\\\\");
                        break;

                    case '\n':
                        resultado.Append("\\n");
                        break;

                    case '\r':
                        resultado.Append("\\r");
                        break;

                    case '\t':
                        resultado.Append("\\t");
                        break;

                    default:
                        if (caracter < 32)
                            resultado.Append("\\u" + ((int)caracter).ToString("x4"));
                        else
                            resultado.Append(caracter);
                        break;
                }
            }

            resultado.Append("\"");

            return resultado.ToString();
        }

        // VALIDACIONES

        private void ValidarUsuario(
            Usuario usuario,
            bool validarPassword)
        {
            if (usuario == null)
                throw new ArgumentNullException(
                    "usuario",
                    "El usuario no puede ser nulo."
                );

            if (string.IsNullOrWhiteSpace(usuario.Nombre))
                throw new ArgumentException(
                    "El nombre es obligatorio."
                );

            usuario.Nombre = usuario.Nombre.Trim();

            if (usuario.Nombre.Length > 100)
                throw new ArgumentException(
                    "El nombre no puede superar los 100 caracteres."
                );

            if (string.IsNullOrWhiteSpace(usuario.Apellido))
                throw new ArgumentException(
                    "El apellido es obligatorio."
                );

            usuario.Apellido = usuario.Apellido.Trim();

            if (usuario.Apellido.Length > 100)
                throw new ArgumentException(
                    "El apellido no puede superar los 100 caracteres."
                );

            if (string.IsNullOrWhiteSpace(usuario.NombreUsuario))
                throw new ArgumentException(
                    "El nombre de usuario es obligatorio."
                );

            usuario.NombreUsuario = usuario.NombreUsuario.Trim();

            if (usuario.NombreUsuario.Length > 60)
                throw new ArgumentException(
                    "El nombre de usuario no puede superar los 60 caracteres."
                );

            if (!string.IsNullOrWhiteSpace(usuario.Email))
            {
                usuario.Email = usuario.Email.Trim();

                if (usuario.Email.Length > 254)
                    throw new ArgumentException(
                        "El email no puede superar los 254 caracteres."
                    );

                if (!usuario.Email.Contains("@"))
                    throw new ArgumentException(
                        "El email ingresado no es válido."
                    );
            }
            else
            {
                usuario.Email = null;
            }

            if (validarPassword)
            {
                if (string.IsNullOrWhiteSpace(usuario.PasswordHash))
                    throw new ArgumentException(
                        "El hash de contraseña es obligatorio."
                    );

                if (usuario.PasswordHash.Length > 500)
                    throw new ArgumentException(
                        "El hash de contraseña supera los 500 caracteres."
                    );
            }
        }

        private void ValidarRol(int idRol)
        {
            if (idRol <= 0)
                throw new ArgumentException(
                    "Debe seleccionar un rol válido."
                );

            Rol rol = rolRepository.ObtenerPorId(idRol);

            if (rol == null)
                throw new Exception("El rol seleccionado no existe.");

            if (!rol.Activo)
                throw new Exception(
                    "No se puede asignar un rol inactivo."
                );
        }

        private void ValidarId(int id)
        {
            if (id <= 0)
                throw new ArgumentException(
                    "El identificador debe ser mayor a cero."
                );
        }

        private void ValidarResponsable(int? idUsuarioResponsable)
        {
            if (idUsuarioResponsable.HasValue &&
                idUsuarioResponsable.Value <= 0)
            {
                throw new ArgumentException(
                    "El ID del usuario responsable debe ser mayor a cero."
                );
            }
        }
    }
}
