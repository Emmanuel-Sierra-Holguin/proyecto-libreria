using System;
using System.Collections.Generic;
using BibliotecaMenu.Models;

namespace BibliotecaMenu.Repositories
{
    public interface IPrestamoRepository
    {
        long Crear(Prestamo prestamo);
        IReadOnlyList<Prestamo> ObtenerTodos();
        Prestamo? ObtenerPorId(long id);
        bool Actualizar(Prestamo prestamo);
        bool Eliminar(long id);
        long CrearConTransaccion(Prestamo prestamo);
        bool RegistrarDevolucionConTransaccion(long prestamoId, DateTime fechaDevolucion);
    }
}