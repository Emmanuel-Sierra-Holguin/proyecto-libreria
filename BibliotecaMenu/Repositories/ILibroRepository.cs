using System.Collections.Generic;
using BibliotecaMenu.Models;

namespace BibliotecaMenu.Repositories
{
    public interface ILibroRepository
    {
        long Crear(Libro libro);
        IReadOnlyList<Libro> ObtenerTodos();
        Libro? ObtenerPorId(long id);
        bool Actualizar(Libro libro);
        bool Eliminar(long id);
    }
}