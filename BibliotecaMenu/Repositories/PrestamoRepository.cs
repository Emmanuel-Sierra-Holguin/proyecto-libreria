using System;
using System.Collections.Generic;
using System.Globalization;
using BibliotecaMenu.Data;
using BibliotecaMenu.Models;
using Microsoft.Data.Sqlite;

namespace BibliotecaMenu.Repositories
{
    public class PrestamoRepository : IPrestamoRepository
    {
        private readonly Database _database;

        public PrestamoRepository(Database database)
        {
            _database = database;
        }

        public long Crear(Prestamo prestamo)
        {
            const string sql = @"
                INSERT INTO prestamos (libro_id, usuario_id, fecha_prestamo, fecha_limite, fecha_devolucion, estado)
                VALUES (@libro_id, @usuario_id, @fecha_prestamo, @fecha_limite, @fecha_devolucion, @estado)
                RETURNING id;";

            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = sql;

            command.Parameters.AddWithValue("@libro_id", prestamo.LibroId);
            command.Parameters.AddWithValue("@usuario_id", prestamo.UsuarioId);
            command.Parameters.AddWithValue("@fecha_prestamo", prestamo.FechaInicio.ToString("o", CultureInfo.InvariantCulture));
            command.Parameters.AddWithValue("@fecha_limite", prestamo.FechaLimite.ToString("o", CultureInfo.InvariantCulture));
            command.Parameters.AddWithValue("@fecha_devolucion",
            prestamo.FechaDevolucion.HasValue ? prestamo.FechaDevolucion.Value.ToString("o", CultureInfo.InvariantCulture) : DBNull.Value);
            command.Parameters.AddWithValue("@estado", prestamo.Estado.ToString());

            object? result = command.ExecuteScalar();
            return result is null or DBNull ? 0L : Convert.ToInt64(result, CultureInfo.InvariantCulture);
        }

        private static Prestamo MapearPrestamo(SqliteDataReader reader)
        {
            DateTime fechaInicio = DateTime.Parse(reader.GetString(3), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);
            DateTime fechaLimite = DateTime.Parse(reader.GetString(4), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);
            DateTime? fechaDevolucion = reader.IsDBNull(5)
                ? null
                : DateTime.Parse(reader.GetString(5), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);

            string estadoTexto = reader.IsDBNull(6) ? string.Empty : reader.GetString(6);
            EstadoPrestamo estado = Enum.TryParse<EstadoPrestamo>(estadoTexto, ignoreCase: true, out var parsed)
                ? parsed
                : EstadoPrestamo.Activo;

            return new Prestamo
            {
                Id = reader.GetInt64(0),
                LibroId = reader.GetInt64(1),
                UsuarioId = reader.GetInt64(2),
                FechaInicio = fechaInicio,
                FechaLimite = fechaLimite,
                FechaDevolucion = fechaDevolucion,
                Estado = estado,
                PrestamoActivo = estado == EstadoPrestamo.Activo || estado == EstadoPrestamo.Vencido
            };
        }

        public IReadOnlyList<Prestamo> ObtenerTodos()
        {
            var prestamos = new List<Prestamo>();
            const string sql = @"
                SELECT id, libro_id, usuario_id, fecha_prestamo, fecha_limite, fecha_devolucion, estado
                FROM prestamos
                ORDER BY id;";

            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = sql;

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                prestamos.Add(MapearPrestamo(reader));
            }

            return prestamos;
        }

        public Prestamo? ObtenerPorId(long id)
        {
            const string sql = @"
                SELECT id, libro_id, usuario_id, fecha_prestamo, fecha_limite, fecha_devolucion, estado
                FROM prestamos
                WHERE id = @id;";

            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = sql;
            command.Parameters.AddWithValue("@id", id);

            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                return MapearPrestamo(reader);
            }

            return null;
        }

        public bool Actualizar(Prestamo prestamo)
        {
            const string sql = @"
                UPDATE prestamos
                SET libro_id = @libro_id,
                    usuario_id = @usuario_id,
                    fecha_prestamo = @fecha_prestamo,
                    fecha_limite = @fecha_limite,
                    fecha_devolucion = @fecha_devolucion,
                    estado = @estado
                WHERE id = @id;";

            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = sql;

            command.Parameters.AddWithValue("@id", prestamo.Id);
            command.Parameters.AddWithValue("@libro_id", prestamo.LibroId);
            command.Parameters.AddWithValue("@usuario_id", prestamo.UsuarioId);
            command.Parameters.AddWithValue("@fecha_prestamo", prestamo.FechaInicio.ToString("o", CultureInfo.InvariantCulture));
            command.Parameters.AddWithValue("@fecha_limite", prestamo.FechaLimite.ToString("o", CultureInfo.InvariantCulture));
            command.Parameters.AddWithValue("@fecha_devolucion",
                prestamo.FechaDevolucion.HasValue ? prestamo.FechaDevolucion.Value.ToString("o", CultureInfo.InvariantCulture) : DBNull.Value);
            command.Parameters.AddWithValue("@estado", prestamo.Estado.ToString());

            int filasAfectadas = command.ExecuteNonQuery();
            return filasAfectadas > 0;
        }

        public bool Eliminar(long id)
        {
            const string sql = @"
                DELETE FROM prestamos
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