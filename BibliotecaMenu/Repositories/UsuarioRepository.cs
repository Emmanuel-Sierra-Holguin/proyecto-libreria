using System;
using System.Collections.Generic;
using System.Data;
using BibliotecaMenu.Data;
using BibliotecaMenu.Models;
using Microsoft.Data.Sqlite;

namespace BibliotecaMenu.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly Database _database;

        public UsuarioRepository(Database database)
        {
            _database = database;
        }

        public long Crear(Usuario usuario)
        {
            const string sql = @"
                INSERT INTO usuarios (documento, nombre, correo, telefono, activo)
                VALUES (@documento, @nombre, @correo, @telefono, @activo)
                RETURNING id;";

            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = sql;

            command.Parameters.AddWithValue("@documento", usuario.Documento ?? string.Empty);
            command.Parameters.AddWithValue("@nombre", usuario.Nombre ?? string.Empty);
            command.Parameters.AddWithValue("@correo", usuario.Correo ?? string.Empty);
            command.Parameters.AddWithValue("@telefono", usuario.Telefono ?? string.Empty);
            command.Parameters.AddWithValue("@activo", usuario.Activo ? 1 : 0);

            object? result = command.ExecuteScalar();
            return result is null or DBNull ? 0L : Convert.ToInt64(result);
        }

        private static Usuario MapearUsuario(SqliteDataReader reader)
        {
            return new Usuario
            {
                Id = reader.GetInt64(0),
                Documento = reader.GetString(1),
                Nombre = reader.GetString(2),
                Correo = reader.GetString(3),
                Telefono = reader.GetString(4),
                Activo = reader.GetInt32(5) == 1
            };
        }

        public IReadOnlyList<Usuario> ObtenerTodos()
        {
            var usuarios = new List<Usuario>();
            const string sql = @"
                SELECT id, documento, nombre, correo, telefono, activo
                FROM usuarios
                ORDER BY id;";

            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = sql;

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                usuarios.Add(MapearUsuario(reader));
            }

            return usuarios;
        }

        public Usuario? ObtenerPorId(long id)
        {
            const string sql = @"
                SELECT id, documento, nombre, correo, telefono, activo
                FROM usuarios
                WHERE id = @id;";

            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = sql;
            command.Parameters.AddWithValue("@id", id);

            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                return MapearUsuario(reader);
            }

            return null;
        }

        public bool Actualizar(Usuario usuario)
        {
            const string sql = @"
                UPDATE usuarios
                SET documento = @documento,
                    nombre = @nombre,
                    correo = @correo,
                    telefono = @telefono,
                    activo = @activo
                WHERE id = @id;";

            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = sql;

            command.Parameters.AddWithValue("@id", usuario.Id);
            command.Parameters.AddWithValue("@documento", usuario.Documento ?? string.Empty);
            command.Parameters.AddWithValue("@nombre", usuario.Nombre ?? string.Empty);
            command.Parameters.AddWithValue("@correo", usuario.Correo ?? string.Empty);
            command.Parameters.AddWithValue("@telefono", usuario.Telefono ?? string.Empty);
            command.Parameters.AddWithValue("@activo", usuario.Activo ? 1 : 0);

            int filasAfectadas = command.ExecuteNonQuery();
            return filasAfectadas > 0;
        }

        public bool Eliminar(long id)
        {
            const string sql = @"
                DELETE FROM usuarios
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