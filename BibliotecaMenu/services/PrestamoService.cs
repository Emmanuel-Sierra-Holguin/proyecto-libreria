using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using BibliotecaMenu.Data;
using BibliotecaMenu.Models;
using BibliotecaMenu.Repositories;
using Microsoft.Data.Sqlite;

namespace BibliotecaMenu.Services
{
    public class LibroNoDisponibleException : Exception
    {
        public LibroNoDisponibleException()
            : base("El libro no está disponible para préstamo.")
        {
        }

        public LibroNoDisponibleException(string message)
            : base(message)
        {
        }

        public LibroNoDisponibleException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }

    public class PrestamoService
    {
        private readonly IPrestamoRepository _prestamoRepository;
        private readonly ILibroRepository _libroRepository;
        private readonly Database _database;

        public PrestamoService(
            IPrestamoRepository prestamoRepository,
            ILibroRepository libroRepository,
            Database database)
        {
            _prestamoRepository = prestamoRepository;
            _libroRepository = libroRepository;
            _database = database;
        }

        public bool CrearPrestamo(Libro libro, Usuario usuario, int diasPlazo = 7)
        {
            if (libro == null || usuario == null)
            {
                throw new ArgumentException("El libro y el usuario son obligatorios.");
            }
            if (!usuario.Activo)
            {
                throw new InvalidOperationException("El usuario está inactivo y no puede solicitar préstamos.");
            }
            if (!libro.Disponible)
            {
                throw new LibroNoDisponibleException($"El libro '{libro.Titulo ?? string.Empty}' no está disponible.");
            }

            Prestamo nuevoPrestamo = new Prestamo(libro, usuario, diasPlazo);
            long idCreado = _prestamoRepository.CrearConTransaccion(nuevoPrestamo);
            if (idCreado <= 0)
            {
                return false;
            }

            nuevoPrestamo.Id = idCreado;
            libro.Disponible = false;
            return true;
        }

        public bool TienePrestamoActivoUsuario(long usuarioId)
        {
            foreach (Prestamo prestamo in _prestamoRepository.ObtenerTodos())
            {
                prestamo.EstaVencido();
                if (prestamo.UsuarioId == usuarioId &&
                    prestamo.PrestamoActivo &&
                    prestamo.Estado != EstadoPrestamo.Devuelto)
                {
                    return true;
                }
            }
            return false;
        }

        public List<Prestamo> ObtenerTodos()
        {
            List<Prestamo> lista = _prestamoRepository.ObtenerTodos().ToList();
            foreach (Prestamo prestamo in lista)
            {
                prestamo.EstaVencido();
            }
            return lista;
        }

        public List<Prestamo> ObtenerActivos()
        {
            List<Prestamo> activos = new List<Prestamo>();
            foreach (Prestamo prestamo in _prestamoRepository.ObtenerTodos())
            {
                prestamo.EstaVencido();
                if (prestamo.PrestamoActivo && prestamo.Estado == EstadoPrestamo.Activo)
                {
                    activos.Add(prestamo);
                }
            }
            return activos;
        }

        public List<Prestamo> ObtenerDevueltos()
        {
            return _prestamoRepository.ObtenerTodos()
                .Where(prestamo => prestamo.Estado == EstadoPrestamo.Devuelto)
                .ToList();
        }

        public List<Prestamo> ObtenerVencidos()
        {
            List<Prestamo> vencidos = new List<Prestamo>();
            foreach (Prestamo prestamo in _prestamoRepository.ObtenerTodos())
            {
                if (prestamo.EstaVencido())
                {
                    vencidos.Add(prestamo);
                }
            }
            return vencidos;
        }

        public Prestamo? BuscarPorId(long id)
        {
            Prestamo? prestamo = _prestamoRepository.ObtenerPorId(id);
            if (prestamo != null)
            {
                prestamo.EstaVencido();
            }
            return prestamo;
        }

        public List<Prestamo> OrdenarPorFechaLimite()
        {
            return _prestamoRepository.ObtenerTodos()
                .OrderBy(prestamo => prestamo.FechaLimite)
                .ToList();
        }

        public bool RegistrarDevolucion(long idPrestamo)
        {
            Prestamo? encontrado = _prestamoRepository.ObtenerPorId(idPrestamo);
            if (encontrado == null)
            {
                return false;
            }
            if (encontrado.Estado == EstadoPrestamo.Devuelto || !encontrado.PrestamoActivo)
            {
                return false;
            }

            return _prestamoRepository.RegistrarDevolucionConTransaccion(idPrestamo, DateTime.Now);
        }

        public bool EliminarPrestamo(long idPrestamo)
        {
            Prestamo? encontrado = _prestamoRepository.ObtenerPorId(idPrestamo);
            if (encontrado == null)
            {
                return false;
            }

            using var connection = _database.GetConnection();
            using var transaction = connection.BeginTransaction();
            try
            {
                if (encontrado.PrestamoActivo && encontrado.Estado != EstadoPrestamo.Devuelto)
                {
                    using var cmdLibro = connection.CreateCommand();
                    cmdLibro.Transaction = transaction;
                    cmdLibro.CommandText = "UPDATE libros SET disponible = 1 WHERE id = @libro_id;";
                    cmdLibro.Parameters.AddWithValue("@libro_id", encontrado.LibroId);
                    cmdLibro.ExecuteNonQuery();
                }

                int filasEliminadas;
                using (var cmdDelete = connection.CreateCommand())
                {
                    cmdDelete.Transaction = transaction;
                    cmdDelete.CommandText = "DELETE FROM prestamos WHERE id = @id;";
                    cmdDelete.Parameters.AddWithValue("@id", idPrestamo);
                    filasEliminadas = cmdDelete.ExecuteNonQuery();
                }

                transaction.Commit();
                return filasEliminadas > 0;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public int TotalPrestamos()
        {
            const string sql = "SELECT COUNT(*) FROM prestamos;";
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = sql;
            object? result = command.ExecuteScalar();
            return result is null or DBNull
                ? 0
                : Convert.ToInt32(result, CultureInfo.InvariantCulture);
        }

        public int PrestamosActivos()
        {
            return ObtenerActivos().Count;
        }

        public int PrestamosDevueltos()
        {
            return ObtenerDevueltos().Count;
        }

        public int PrestamosVencidos()
        {
            return ObtenerVencidos().Count;
        }

        public double PromedioDiasPrestamo()
        {
            List<Prestamo> lista = _prestamoRepository.ObtenerTodos().ToList();
            if (lista.Count == 0)
            {
                return 0;
            }

            int sumaDias = 0;
            foreach (Prestamo prestamo in lista)
            {
                sumaDias += prestamo.DiasTranscurridos();
            }

            return (double)sumaDias / lista.Count;
        }
    }
}