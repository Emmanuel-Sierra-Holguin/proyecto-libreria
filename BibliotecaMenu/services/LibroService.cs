using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using BibliotecaMenu.Data;
using BibliotecaMenu.Models;
using BibliotecaMenu.Repositories;

namespace BibliotecaMenu.Services
{
    public class LibroService
    {
        private readonly ILibroRepository _libroRepository;
        private readonly Database _database;

        public LibroService(ILibroRepository libroRepository, Database database)
        {
            _libroRepository = libroRepository;
            _database = database;
        }

        // AGREGAR LIBRO
        public long AgregarLibro(Libro libro)
        {
            if (libro == null)
            {
                throw new ArgumentNullException(nameof(libro));
            }

            return _libroRepository.Crear(libro);
        }

        // OBTENER TODOS LOS LIBROS
        public List<Libro> ObtenerTodos()
        {
            return _libroRepository.ObtenerTodos().ToList();
        }

        // BUSQUEDAS POR CRITERIO
        public Libro? BuscarPorId(long id)
        {
            return _libroRepository.ObtenerPorId(id);
        }

        public List<Libro> BuscarPorTitulo(string titulo)
        {
            string filtro = (titulo ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(filtro))
            {
                return new List<Libro>();
            }

            return _libroRepository.ObtenerTodos()
                .Where(libro => (libro.Titulo ?? string.Empty)
                    .Contains(filtro, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public List<Libro> BuscarPorAutor(string autor)
        {
            string filtro = (autor ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(filtro))
            {
                return new List<Libro>();
            }

            return _libroRepository.ObtenerTodos()
                .Where(libro => (libro.Autor ?? string.Empty)
                    .Contains(filtro, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        // ACTUALIZAR LIBRO
        public bool ActualizarLibro(long id, string nuevoTitulo, string nuevoAutor, string nuevaCategoria, int nuevoAnio)
        {
            Libro? libroExistente = _libroRepository.ObtenerPorId(id);
            if (libroExistente == null)
            {
                return false;
            }

            libroExistente.Titulo = nuevoTitulo ?? string.Empty;
            libroExistente.Autor = nuevoAutor ?? string.Empty;
            libroExistente.Categoria = nuevaCategoria ?? string.Empty;
            libroExistente.Anio = nuevoAnio;

            return _libroRepository.Actualizar(libroExistente);
        }

        // ELIMINAR LIBRO POR ID
        public bool EliminarLibro(long id)
        {
            return _libroRepository.Eliminar(id);
        }

        // ORDENAR POR AÑO (Mayor a menor)
        public List<Libro> OrdenarPorAnio()
        {
            return _libroRepository.ObtenerTodos()
                .OrderByDescending(libro => libro.Anio)
                .ToList();
        }

        // KPIs (Contadores con ExecuteScalar en SQLite)
        public int TotalLibros()
        {
            const string sql = "SELECT COUNT(*) FROM libros;";

            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = sql;

            object? result = command.ExecuteScalar();
            return result is null or DBNull
                ? 0
                : Convert.ToInt32(result, CultureInfo.InvariantCulture);
        }

        public int LibrosDisponibles()
        {
            const string sql = "SELECT COUNT(*) FROM libros WHERE disponible = 1;";

            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = sql;

            object? result = command.ExecuteScalar();
            return result is null or DBNull
                ? 0
                : Convert.ToInt32(result, CultureInfo.InvariantCulture);
        }

        public int LibrosPrestados()
        {
            return _libroRepository.ObtenerTodos().Count(libro => !libro.Disponible);
        }
    }
}