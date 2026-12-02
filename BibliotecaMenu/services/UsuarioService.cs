using System;
using System.Collections.Generic;
using System.Linq;
using BibliotecaMenu.Models;
using BibliotecaMenu.Repositories;

namespace BibliotecaMenu.Services
{
    public class UsuarioService
    {
        private readonly IUsuarioRepository _usuarioRepository;

        public UsuarioService(IUsuarioRepository usuarioRepository)
        {
            _usuarioRepository = usuarioRepository;
        }

        // AGREGAR USUARIO
        public long AgregarUsuario(Usuario usuario)
        {
            if (usuario == null)
            {
                throw new ArgumentNullException(nameof(usuario));
            }

            return _usuarioRepository.Crear(usuario);
        }

        // OBTENER TODOS LOS USUARIOS
        public List<Usuario> ObtenerTodos()
        {
            return _usuarioRepository.ObtenerTodos().ToList();
        }

        // BUSQUEDAS POR CRITERIO
        public Usuario? BuscarPorId(long id)
        {
            return _usuarioRepository.ObtenerPorId(id);
        }

        public List<Usuario> BuscarPorNombre(string nombre)
        {
            string filtro = (nombre ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(filtro))
            {
                return new List<Usuario>();
            }

            return _usuarioRepository.ObtenerTodos()
                .Where(usuario => (usuario.Nombre ?? string.Empty)
                    .Contains(filtro, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        // ACTUALIZAR USUARIO
        public bool ActualizarUsuario(long id, string nuevoNombre, string nuevoCorreo, string nuevoTelefono)
        {
            Usuario? usuarioEncontrado = _usuarioRepository.ObtenerPorId(id);
            if (usuarioEncontrado == null)
            {
                return false;
            }

            usuarioEncontrado.Nombre = nuevoNombre ?? string.Empty;
            usuarioEncontrado.Correo = nuevoCorreo ?? string.Empty;
            usuarioEncontrado.Telefono = nuevoTelefono ?? string.Empty;

            return _usuarioRepository.Actualizar(usuarioEncontrado);
        }

        // ELIMINAR USUARIO POR ID
        public bool EliminarUsuario(long id)
        {
            return _usuarioRepository.Eliminar(id);
        }

        // ORDENAR POR NOMBRE
        public List<Usuario> OrdenarPorNombre()
        {
            return _usuarioRepository.ObtenerTodos()
                .OrderBy(usuario => usuario.Nombre ?? string.Empty, StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        // KPI (Contadores)
        public int TotalUsuarios()
        {
            return _usuarioRepository.ObtenerTodos().Count;
        }

        public int UsuarioActivo()
        {
            return _usuarioRepository.ObtenerTodos().Count(usuario => usuario.Activo);
        }

        public int UsuarioDesactivado()
        {
            return _usuarioRepository.ObtenerTodos().Count(usuario => !usuario.Activo);
        }
    }
}