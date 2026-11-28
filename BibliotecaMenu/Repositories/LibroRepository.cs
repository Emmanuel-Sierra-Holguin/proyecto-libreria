using System;
using System.Collections.Generic;
using System.Data;
using BibliotecaMenu.Data;
using BibliotecaMenu.Models;
using Microsoft.Data.Sqlite;

namespace BibliotecaMenu.Repositories
{
    public class LibroRepository : ILibroRepository
    {
        private readonly Database _database;

        public LibroRepository(Database database)
        {
            _database = database;
        }

        public long Crear(Libro libro)
        {
            const string sql = @"
                INSERT INTO libros (isbn, titulo, autor, categoria, anio, disponible)
                VALUES (@isbn, @titulo, @autor, @categoria, @anio, @disponible)
                RETURNING id;";

            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = sql;

            command.Parameters.AddWithValue("@isbn", libro.Isbn ?? string.Empty);
            command.Parameters.AddWithValue("@titulo", libro.Titulo ?? string.Empty);
            command.Parameters.AddWithValue("@autor", libro.Autor ?? string.Empty);
            command.Parameters.AddWithValue("@categoria", libro.Categoria ?? string.Empty);
            command.Parameters.AddWithValue("@anio", libro.Anio);
            command.Parameters.AddWithValue("@disponible", libro.Disponible ? 1 : 0);

            object? result = command.ExecuteScalar();
            return result is null or DBNull ? 0L : Convert.ToInt64(result);
        }

        private static Libro MapearLibro(SqliteDataReader reader)
        {
            var libro = new Libro
            {
                Id = reader.GetInt64(0),
                Isbn = reader.GetString(1),
                Titulo = reader.GetString(2),
                Autor = reader.GetString(3),
                Categoria = reader.GetString(4),
                Anio = reader.GetInt32(5),
                Disponible = reader.GetInt32(6) == 1
            };

            return libro;
        }

        public IReadOnlyList<Libro> ObtenerTodos()
        {
            var libros = new List<Libro>();
            const string sql = @"
                SELECT id, isbn, titulo, autor, categoria, anio, disponible
                FROM libros
                ORDER BY id;";

            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = sql;

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                libros.Add(MapearLibro(reader));
            }

            return libros;
        }

        public Libro? ObtenerPorId(long id)
        {
            const string sql = @"
                SELECT id, isbn, titulo, autor, categoria, anio, disponible
                FROM libros
                WHERE id = @id;";

            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = sql;
            command.Parameters.AddWithValue("@id", id);

            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                return MapearLibro(reader);
            }

            return null;
        }

        public bool Actualizar(Libro libro)
        {
            const string sql = @"
                UPDATE libros
                SET isbn = @isbn,
                    titulo = @titulo,
                    autor = @autor,
                    categoria = @categoria,
                    anio = @anio,
                    disponible = @disponible
                WHERE id = @id;";

            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = sql;

            command.Parameters.AddWithValue("@id", libro.Id);
            command.Parameters.AddWithValue("@isbn", libro.Isbn ?? string.Empty);
            command.Parameters.AddWithValue("@titulo", libro.Titulo ?? string.Empty);
            command.Parameters.AddWithValue("@autor", libro.Autor ?? string.Empty);
            command.Parameters.AddWithValue("@categoria", libro.Categoria ?? string.Empty);
            command.Parameters.AddWithValue("@anio", libro.Anio);
            command.Parameters.AddWithValue("@disponible", libro.Disponible ? 1 : 0);

            int filasAfectadas = command.ExecuteNonQuery();
            return filasAfectadas > 0;
        }

        public bool Eliminar(long id)
        {
            const string sql = @"
                DELETE FROM libros
                WHERE id = @id;";

            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = sql;
            command.Parameters.AddWithValue("@id", id);

            int filasAfectadas = command.ExecuteNonQuery();
            return filasAfectadas > 0;
        }
    }
}