using System;
using System.Collections.Generic;
using System.Globalization;
using BibliotecaMenu.Data;
using BibliotecaMenu.Models;
using BibliotecaMenu.Services;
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
                prestamo.FechaDevolucion.HasValue
                    ? prestamo.FechaDevolucion.Value.ToString("o", CultureInfo.InvariantCulture)
                    : DBNull.Value);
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

            string libroTitulo = reader.FieldCount > 7 && !reader.IsDBNull(7) ? reader.GetString(7) : string.Empty;
            string usuarioNombre = reader.FieldCount > 8 && !reader.IsDBNull(8) ? reader.GetString(8) : string.Empty;

            return new Prestamo
            {
                Id = reader.GetInt64(0),
                LibroId = reader.GetInt64(1),
                UsuarioId = reader.GetInt64(2),
                FechaInicio = fechaInicio,
                FechaLimite = fechaLimite,
                FechaDevolucion = fechaDevolucion,
                Estado = estado,
                PrestamoActivo = estado == EstadoPrestamo.Activo || estado == EstadoPrestamo.Vencido,
                LibroTitulo = libroTitulo,
                UsuarioNombre = usuarioNombre
            };
        }

        public IReadOnlyList<Prestamo> ObtenerTodos()
        {
            var prestamos = new List<Prestamo>();
            const string sql = @"
                SELECT p.id, p.libro_id, p.usuario_id, p.fecha_prestamo, p.fecha_limite, p.fecha_devolucion, p.estado,
                       COALESCE(l.titulo, '') AS libro_titulo,
                       COALESCE(u.nombre, '') AS usuario_nombre
                FROM prestamos p
                LEFT JOIN libros l ON p.libro_id = l.id
                LEFT JOIN usuarios u ON p.usuario_id = u.id
                ORDER BY p.id;";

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
                SELECT p.id, p.libro_id, p.usuario_id, p.fecha_prestamo, p.fecha_limite, p.fecha_devolucion, p.estado,
                       COALESCE(l.titulo, '') AS libro_titulo,
                       COALESCE(u.nombre, '') AS usuario_nombre
                FROM prestamos p
                LEFT JOIN libros l ON p.libro_id = l.id
                LEFT JOIN usuarios u ON p.usuario_id = u.id
                WHERE p.id = @id;";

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
                prestamo.FechaDevolucion.HasValue
                    ? prestamo.FechaDevolucion.Value.ToString("o", CultureInfo.InvariantCulture)
                    : DBNull.Value);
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

        public long CrearConTransaccion(Prestamo prestamo)
        {
            const string sqlInsertPrestamo = @"
                INSERT INTO prestamos (libro_id, usuario_id, fecha_prestamo, fecha_limite, fecha_devolucion, estado)
                VALUES (@libro_id, @usuario_id, @fecha_prestamo, @fecha_limite, @fecha_devolucion, @estado)
                RETURNING id;";
            const string sqlMarcarLibroNoDisponible = @"
                UPDATE libros
                SET disponible = 0
                WHERE id = @libro_id AND disponible = 1;";

            using var connection = _database.GetConnection();
            using var transaction = connection.BeginTransaction();
            try
            {
                long nuevoId;
                using (var cmdInsert = connection.CreateCommand())
                {
                    cmdInsert.Transaction = transaction;
                    cmdInsert.CommandText = sqlInsertPrestamo;
                    cmdInsert.Parameters.AddWithValue("@libro_id", prestamo.LibroId);
                    cmdInsert.Parameters.AddWithValue("@usuario_id", prestamo.UsuarioId);
                    cmdInsert.Parameters.AddWithValue("@fecha_prestamo", prestamo.FechaInicio.ToString("o", CultureInfo.InvariantCulture));
                    cmdInsert.Parameters.AddWithValue("@fecha_limite", prestamo.FechaLimite.ToString("o", CultureInfo.InvariantCulture));
                    cmdInsert.Parameters.AddWithValue("@fecha_devolucion",
                        prestamo.FechaDevolucion.HasValue
                            ? prestamo.FechaDevolucion.Value.ToString("o", CultureInfo.InvariantCulture)
                            : DBNull.Value);
                    cmdInsert.Parameters.AddWithValue("@estado", EstadoPrestamo.Activo.ToString());

                    object? result = cmdInsert.ExecuteScalar();
                    nuevoId = result is null or DBNull ? 0L : Convert.ToInt64(result, CultureInfo.InvariantCulture);
                }

                if (nuevoId <= 0)
                {
                    throw new InvalidOperationException("No se pudo insertar el préstamo.");
                }

                using (var cmdUpdateLibro = connection.CreateCommand())
                {
                    cmdUpdateLibro.Transaction = transaction;
                    cmdUpdateLibro.CommandText = sqlMarcarLibroNoDisponible;
                    cmdUpdateLibro.Parameters.AddWithValue("@libro_id", prestamo.LibroId);
                    int filasLibro = cmdUpdateLibro.ExecuteNonQuery();
                    if (filasLibro <= 0)
                    {
                        throw new LibroNoDisponibleException("El libro no existe o ya se encuentra prestado.");
                    }
                }

                transaction.Commit();
                return nuevoId;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public bool RegistrarDevolucionConTransaccion(long prestamoId, DateTime fechaDevolucion)
        {
            const string sqlObtenerLibro = @"
                SELECT libro_id
                FROM prestamos
                WHERE id = @id AND lower(estado) <> 'devuelto';";
            const string sqlActualizarPrestamo = @"
                UPDATE prestamos
                SET fecha_devolucion = @fecha_devolucion,
                    estado = @estado
                WHERE id = @id;";
            const string sqlMarcarLibroDisponible = @"
                UPDATE libros
                SET disponible = 1
                WHERE id = @libro_id;";

            using var connection = _database.GetConnection();
            using var transaction = connection.BeginTransaction();
            try
            {
                long libroId;
                using (var cmdSelect = connection.CreateCommand())
                {
                    cmdSelect.Transaction = transaction;
                    cmdSelect.CommandText = sqlObtenerLibro;
                    cmdSelect.Parameters.AddWithValue("@id", prestamoId);
                    object? libroObj = cmdSelect.ExecuteScalar();
                    if (libroObj is null or DBNull)
                    {
                        transaction.Rollback();
                        return false;
                    }
                    libroId = Convert.ToInt64(libroObj, CultureInfo.InvariantCulture);
                }

                using (var cmdUpdatePrestamo = connection.CreateCommand())
                {
                    cmdUpdatePrestamo.Transaction = transaction;
                    cmdUpdatePrestamo.CommandText = sqlActualizarPrestamo;
                    cmdUpdatePrestamo.Parameters.AddWithValue("@id", prestamoId);
                    cmdUpdatePrestamo.Parameters.AddWithValue("@fecha_devolucion", fechaDevolucion.ToString("o", CultureInfo.InvariantCulture));
                    cmdUpdatePrestamo.Parameters.AddWithValue("@estado", EstadoPrestamo.Devuelto.ToString());
                    int filasPrestamo = cmdUpdatePrestamo.ExecuteNonQuery();
                    if (filasPrestamo <= 0)
                    {
                        throw new InvalidOperationException("No se pudo actualizar el estado del préstamo.");
                    }
                }

                using (var cmdUpdateLibro = connection.CreateCommand())
                {
                    cmdUpdateLibro.Transaction = transaction;
                    cmdUpdateLibro.CommandText = sqlMarcarLibroDisponible;
                    cmdUpdateLibro.Parameters.AddWithValue("@libro_id", libroId);
                    int filasLibro = cmdUpdateLibro.ExecuteNonQuery();
                    if (filasLibro <= 0)
                    {
                        throw new InvalidOperationException("No se pudo actualizar la disponibilidad del libro.");
                    }
                }

                transaction.Commit();
                return true;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }
    }
}