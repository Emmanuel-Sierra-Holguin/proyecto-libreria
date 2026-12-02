using System;
using System.Collections.Generic;
using System.Linq;
using BibliotecaMenu.Data;
using BibliotecaMenu.Models;
using BibliotecaMenu.Repositories;
using BibliotecaMenu.Services;
using Microsoft.Data.Sqlite;

namespace BibliotecaMenu
{
    class Program
    {
        private static readonly Database _database = new Database();
        private static readonly ILibroRepository _libroRepository = new LibroRepository(_database);
        private static readonly IUsuarioRepository _usuarioRepository = new UsuarioRepository(_database);
        private static readonly IPrestamoRepository _prestamoRepository = new PrestamoRepository(_database);

        private static readonly LibroService _libroService = new LibroService(_libroRepository, _database);
        private static readonly UsuarioService _usuarioService = new UsuarioService(_usuarioRepository);
        private static readonly PrestamoService _prestamoService = new PrestamoService(_prestamoRepository, _libroRepository, _database);

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            _database.Initialize();
            ShowMainMenu();
        }

        // ==========================================
        // MENÚ PRINCIPAL
        // ==========================================
        static void ShowMainMenu()
        {
            bool salir = false;
            while (!salir)
            {
                Console.Clear();
                Console.WriteLine(@"
=== MENÚ PRINCIPAL BIBLIOTECA ===
OPCIONES:
0. Ejemplo array vs list
1. Libros
2. Usuarios
3. Préstamos
4. Búsquedas y reportes
5. Guardar / Cargar datos
6. Salir
=================================");
                string opcion = LeerTexto("Seleccionar una opción: ");

                switch (opcion)
                {
                    case "0":
                        CompararArrayVsList();
                        break;
                    case "1":
                        ShowBooksMenu();
                        break;
                    case "2":
                        ShowUsersMenu();
                        break;
                    case "3":
                        ShowLoansMenu();
                        break;
                    case "4":
                        ShowSearchReportsMenu();
                        break;
                    case "5":
                        ShowSaveDataMenu();
                        break;
                    case "6":
                        ConfirmExitAndSave();
                        salir = true;
                        break;
                    default:
                        MostrarError("Opción no válida.");
                        break;
                }
            }
        }

        // ==========================================
        // MÓDULO LIBROS
        // ==========================================
        static void ShowBooksMenu()
        {
            bool volver = false;
            while (!volver)
            {
                Console.Clear();
                Console.WriteLine(@"
=== MENÚ LIBROS ===
OPCIONES:
1. Registrar libro
2. Listar libros
3. Ver detalle de libro
4. Actualizar libro
5. Eliminar libro
6. Volver al menú
=====================");
                string opcion = LeerTexto("Seleccionar una opción: ");

                switch (opcion)
                {
                    case "1":
                        RegisterBook();
                        break;
                    case "2":
                        ListBookMenu();
                        break;
                    case "3":
                        ViewBookDetail();
                        break;
                    case "4":
                        UpdateBookMenu();
                        break;
                    case "5":
                        DeleteBook();
                        break;
                    case "6":
                        volver = true;
                        break;
                    default:
                        MostrarError("Opción no válida.");
                        break;
                }
            }
        }

        static void RegisterBook()
        {
            Console.Clear();
            Console.WriteLine("=== REGISTRO LIBRO ===");

            string titulo = LeerTexto("Título: ");
            string autor = LeerTexto("Autor: ");
            string categoria = LeerTexto("Categoría: ");
            string isbn = LeerTexto("ISBN: ");
            string textoAnio = LeerTexto("Año: ");

            if (string.IsNullOrWhiteSpace(titulo) ||
                string.IsNullOrWhiteSpace(autor) ||
                string.IsNullOrWhiteSpace(categoria) ||
                string.IsNullOrWhiteSpace(isbn))
            {
                MostrarError("Campo vacío, por favor diligenciar lo solicitado.");
                return;
            }

            if (!int.TryParse(textoAnio, out int anio))
            {
                MostrarError("El año debe ser un número entero válido.");
                return;
            }

            try
            {
                Libro nuevoLibro = new Libro(isbn, titulo, autor, categoria, anio)
                {
                    Disponible = true
                };

                long idCreado = _libroService.AgregarLibro(nuevoLibro);
                nuevoLibro.Id = idCreado;

                Console.WriteLine("\n¡Libro registrado exitosamente!");
                Console.WriteLine(nuevoLibro.DetalleCompleto());
            }
            catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
            {
                MostrarError($"Ya existe un libro registrado con el ISBN '{isbn}'.");
                return;
            }
            catch (SqliteException ex)
            {
                MostrarError($"Error de base de datos al registrar el libro: {ex.Message}");
                return;
            }

            ShowReturnMenu();
        }

        static void ListBookMenu()
        {
            bool volver = false;
            while (!volver)
            {
                Console.Clear();
                Console.WriteLine(@"
=== MENÚ LISTA ===
1. Listar todos
2. Listar disponibles
3. Listar prestados
4. Volver menú
=====================");
                string opcion = LeerTexto("Selecciona la opción: ");

                switch (opcion)
                {
                    case "1":
                        ImprimirLibros(_libroService.ObtenerTodos(), "LISTAR TODOS LOS LIBROS", soloDetalle: true);
                        break;
                    case "2":
                        ImprimirLibros(_libroService.ObtenerTodos().Where(l => l.Disponible).ToList(), "LIBROS DISPONIBLES", soloDetalle: false);
                        break;
                    case "3":
                        ImprimirLibros(_libroService.ObtenerTodos().Where(l => !l.Disponible).ToList(), "LIBROS PRESTADOS", soloDetalle: false);
                        break;
                    case "4":
                        volver = true;
                        break;
                    default:
                        MostrarError("Opción no válida.");
                        break;
                }
            }
        }

        static void ViewBookDetail()
        {
            Console.Clear();
            Console.WriteLine("=== DETALLE COMPLETO DE LIBRO ===");

            if (!LeerLong("Buscar por ID: ", out long id))
            {
                return;
            }

            Libro? libro = _libroService.BuscarPorId(id);
            if (libro != null)
            {
                Console.WriteLine();
                Console.WriteLine(libro.DetalleCompleto());
            }
            else
            {
                Console.WriteLine("\n[!AVISO] Libro no encontrado o registrado con ese ID.");
            }

            ShowReturnMenu();
        }

        static void UpdateBookMenu()
        {
            bool volver = false;
            while (!volver)
            {
                Console.Clear();
                Console.WriteLine(@"
=== ACTUALIZAR ===
OPCIONES:
1. Editar título
2. Editar autor
3. Editar año / categoría
4. Volver menú
===================");
                string opcion = LeerTexto("Seleccionar una opción: ");

                switch (opcion)
                {
                    case "1":
                        EditBookTitle();
                        break;
                    case "2":
                        EditBookAuthor();
                        break;
                    case "3":
                        EditBookYearCategory();
                        break;
                    case "4":
                        volver = true;
                        break;
                    default:
                        MostrarError("Opción no válida.");
                        break;
                }
            }
        }

        static void EditBookTitle()
        {
            Console.Clear();
            Console.WriteLine("== EDITAR TÍTULO ==");

            if (!LeerLong("Buscar por ID: ", out long id))
            {
                return;
            }

            Libro? libro = _libroService.BuscarPorId(id);
            if (libro == null)
            {
                Console.WriteLine("\nLibro no encontrado.");
                ShowReturnMenu();
                return;
            }

            string nuevoTitulo = LeerTexto($"Título actual ({libro.Titulo}) - Nuevo título: ");
            if (string.IsNullOrWhiteSpace(nuevoTitulo))
            {
                MostrarError("El título no puede quedar vacío.");
                return;
            }

            bool actualizado = _libroService.ActualizarLibro(libro.Id, nuevoTitulo, libro.Autor, libro.Categoria, libro.Anio);
            Console.WriteLine(actualizado ? "\n¡Libro editado con éxito!" : "\nNo se pudo actualizar el libro.");
            ShowReturnMenu();
        }

        static void EditBookAuthor()
        {
            Console.Clear();
            Console.WriteLine("== EDITAR AUTOR ==");

            if (!LeerLong("Buscar por ID: ", out long id))
            {
                return;
            }

            Libro? libro = _libroService.BuscarPorId(id);
            if (libro == null)
            {
                Console.WriteLine("\nLibro no encontrado.");
                ShowReturnMenu();
                return;
            }

            string nuevoAutor = LeerTexto($"Autor actual ({libro.Autor}) - Nuevo autor: ");
            if (string.IsNullOrWhiteSpace(nuevoAutor))
            {
                MostrarError("El autor no puede quedar vacío.");
                return;
            }

            bool actualizado = _libroService.ActualizarLibro(libro.Id, libro.Titulo, nuevoAutor, libro.Categoria, libro.Anio);
            Console.WriteLine(actualizado ? "\n¡Libro editado con éxito!" : "\nNo se pudo actualizar el libro.");
            ShowReturnMenu();
        }

        static void EditBookYearCategory()
        {
            Console.Clear();
            Console.WriteLine("== EDITAR AÑO / CATEGORÍA ==");

            if (!LeerLong("Buscar por ID: ", out long id))
            {
                return;
            }

            Libro? libro = _libroService.BuscarPorId(id);
            if (libro == null)
            {
                Console.WriteLine("\nLibro no encontrado.");
                ShowReturnMenu();
                return;
            }

            string opcion = LeerTexto("Editar Año (1) o Categoría (2): ");
            if (opcion == "1")
            {
                string textoAnio = LeerTexto($"Año actual ({libro.Anio}) - Nuevo año: ");
                if (!int.TryParse(textoAnio, out int nuevoAnio))
                {
                    MostrarError("Año inválido.");
                    return;
                }

                bool actualizado = _libroService.ActualizarLibro(libro.Id, libro.Titulo, libro.Autor, libro.Categoria, nuevoAnio);
                Console.WriteLine(actualizado ? "\n¡Libro editado con éxito!" : "\nNo se pudo actualizar el libro.");
            }
            else if (opcion == "2")
            {
                string nuevaCategoria = LeerTexto($"Categoría actual ({libro.Categoria}) - Nueva categoría: ");
                if (string.IsNullOrWhiteSpace(nuevaCategoria))
                {
                    MostrarError("La categoría no puede quedar vacía.");
                    return;
                }

                bool actualizado = _libroService.ActualizarLibro(libro.Id, libro.Titulo, libro.Autor, nuevaCategoria, libro.Anio);
                Console.WriteLine(actualizado ? "\n¡Libro editado con éxito!" : "\nNo se pudo actualizar el libro.");
            }
            else
            {
                MostrarError("Opción no válida.");
                return;
            }

            ShowReturnMenu();
        }

        static void DeleteBook()
        {
            Console.Clear();
            Console.WriteLine("=== ELIMINAR LIBRO ===");

            if (!LeerLong("Ingresar ID: ", out long id))
            {
                return;
            }

            Libro? libro = _libroService.BuscarPorId(id);
            if (libro == null)
            {
                Console.WriteLine("\nLibro no encontrado.");
                ShowReturnMenu();
                return;
            }

            if (!libro.Disponible)
            {
                MostrarError("!ADVERTENCIA: No se puede eliminar un libro que está prestado.");
                return;
            }

            Console.WriteLine("\nLibro encontrado:");
            Console.WriteLine(libro.ResumenCorto());
            if (!PedirSiNo("¿Seguro que deseas eliminarlo? (si/no): ", out bool confirmar))
            return;
            if (!confirmar)
            {
                Console.WriteLine("\nEliminación cancelada.");
                ShowReturnMenu();
                return;
                }
            try
            {
                bool eliminado = _libroService.EliminarLibro(id);
                Console.WriteLine(eliminado ? "\n¡Libro eliminado exitosamente!" : "\nNo se pudo eliminar el libro.");
                ShowReturnMenu();
                }
                catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
                    {
                        MostrarError("No se puede eliminar el libro porque tiene préstamos asociados en el historial.");
                        return;
                }
        }

        // ==========================================
        // MÓDULO USUARIOS
        // ==========================================
        static void ShowUsersMenu()
        {
            bool volver = false;
            while (!volver)
            {
                Console.Clear();
                Console.WriteLine(@"
=== MENÚ USUARIOS ===
1. Registrar
2. Listar usuarios
3. Ver detalle usuario
4. Actualizar usuario
5. Eliminar usuario
6. Regresar al menú
=======================");
                string opcion = LeerTexto("Elegir opción: ");

                switch (opcion)
                {
                    case "1":
                        RegisterUser();
                        break;
                    case "2":
                        ListUsers();
                        break;
                    case "3":
                        ViewUserDetail();
                        break;
                    case "4":
                        UpdateUserMenu();
                        break;
                    case "5":
                        DeleteUser();
                        break;
                    case "6":
                        volver = true;
                        break;
                    default:
                        MostrarError("Opción no válida.");
                        break;
                }
            }
        }

        static void RegisterUser()
        {
            Console.Clear();
            Console.WriteLine("=== REGISTRAR USUARIO ===");

            string nombre = LeerTexto("Nombre: ");
            string documento = LeerTexto("Documento: ");
            string correo = LeerTexto("Correo: ");
            string telefono = LeerTexto("Teléfono: ");

            if (string.IsNullOrWhiteSpace(nombre) ||
                string.IsNullOrWhiteSpace(documento) ||
                string.IsNullOrWhiteSpace(correo) ||
                string.IsNullOrWhiteSpace(telefono))
            {
                MostrarError("Campo vacío, por favor diligenciar lo solicitado.");
                return;
            }

            if (!PedirSiNo("¿Activar usuario? (Si/No): ", out bool activo))
            return;

            try
            {
                Usuario nuevoUsuario = new Usuario(documento, nombre, correo, telefono)
                {
                    Activo = activo
                };

                long idCreado = _usuarioService.AgregarUsuario(nuevoUsuario);
                nuevoUsuario.Id = idCreado;

                Console.WriteLine("\nUsuario registrado.");
                Console.WriteLine(nuevoUsuario.DetalleCompleto());
            }
            catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
            {
                MostrarError($"Ya existe un usuario registrado con el documento '{documento}'.");
                return;
            }
            catch (SqliteException ex)
            {
                MostrarError($"Error de base de datos al registrar el usuario: {ex.Message}");
                return;
            }

            ShowReturnMenu();
        }

        static void ListUsers()
        {
            Console.Clear();
            Console.WriteLine("=== LISTA USUARIOS ===");

            List<Usuario> listaUsuarios = _usuarioService.ObtenerTodos();
            if (listaUsuarios.Count > 0)
            {
                foreach (Usuario usuario in listaUsuarios)
                {
                    Console.WriteLine(usuario.ResumenCorto());
                }
            }
            else
            {
                Console.WriteLine("No hay usuarios registrados.");
            }

            ShowReturnMenu();
        }

        static void ViewUserDetail()
        {
            Console.Clear();
            Console.WriteLine("== DETALLE USUARIO ==");

            if (!LeerLong("Ingresa el ID: ", out long id))
            {
                return;
            }

            Usuario? usuario = _usuarioService.BuscarPorId(id);
            if (usuario != null)
            {
                Console.WriteLine();
                Console.WriteLine(usuario.DetalleCompleto());
            }
            else
            {
                Console.WriteLine("Usuario no encontrado.");
            }

            ShowReturnMenu();
        }

        static void UpdateUserMenu()
        {
            bool volver = false;
            while (!volver)
            {
                Console.Clear();
                Console.WriteLine(@"
=== ACTUALIZAR USUARIO ===
1. Editar Nombre
2. Editar Contacto
3. Activar/Desactivar
4. Volver al menú
============================");
                string opcion = LeerTexto("Escribir opción: ");

                switch (opcion)
                {
                    case "1":
                        EditUserName();
                        break;
                    case "2":
                        EditUserContact();
                        break;
                    case "3":
                        ToggleUserActiveStatus();
                        break;
                    case "4":
                        volver = true;
                        break;
                    default:
                        MostrarError("Opción no válida.");
                        break;
                }
            }
        }

        static void EditUserName()
        {
            Console.Clear();
            Console.WriteLine("== EDITAR NOMBRE ==");

            if (!LeerLong("Buscar usuario ID: ", out long id))
            {
                return;
            }

            Usuario? usuario = _usuarioService.BuscarPorId(id);
            if (usuario != null)
            {
                string nuevoNombre = LeerTexto($"Nombre actual ({usuario.Nombre}) - Nuevo nombre: ");
                if (string.IsNullOrWhiteSpace(nuevoNombre))
                {
                    MostrarError("El nombre no puede quedar vacío.");
                    return;
                }

                bool actualizado = _usuarioService.ActualizarUsuario(usuario.Id, nuevoNombre, usuario.Correo, usuario.Telefono);
                Console.WriteLine(actualizado ? "Nombre actualizado con éxito." : "No se pudo actualizar el usuario.");
            }
            else
            {
                Console.WriteLine("Usuario no encontrado.");
            }

            ShowReturnMenu();
        }

        static void EditUserContact()
        {
            Console.Clear();
            Console.WriteLine("== EDITAR CONTACTO ==");

            if (!LeerLong("Buscar usuario ID: ", out long id))
            {
                return;
            }

            Usuario? usuario = _usuarioService.BuscarPorId(id);
            if (usuario != null)
            {
                string entradaCorreo = LeerTexto($"Correo actual ({usuario.Correo}) - Nuevo correo (Enter para mantener): ");
                string nuevoCorreo = string.IsNullOrWhiteSpace(entradaCorreo) ? usuario.Correo : entradaCorreo;

                string entradaTelefono = LeerTexto($"Teléfono actual ({usuario.Telefono}) - Nuevo teléfono (Enter para mantener): ");
                string nuevoTelefono = string.IsNullOrWhiteSpace(entradaTelefono) ? usuario.Telefono : entradaTelefono;

                bool actualizado = _usuarioService.ActualizarUsuario(usuario.Id, usuario.Nombre, nuevoCorreo, nuevoTelefono);
                Console.WriteLine(actualizado ? "Contacto actualizado con éxito." : "No se pudo actualizar el usuario.");
            }
            else
            {
                Console.WriteLine("Usuario no encontrado.");
            }

            ShowReturnMenu();
        }

        static void ToggleUserActiveStatus()
        {
            Console.Clear();
            Console.WriteLine("== CAMBIAR ESTADO ==");

            if (!LeerLong("Buscar usuario ID: ", out long id))
            {
                return;
            }

            Usuario? usuario = _usuarioService.BuscarPorId(id);
            if (usuario != null)
            {
                usuario.Activo = !usuario.Activo;
                bool actualizado = _usuarioRepository.Actualizar(usuario);
                if (actualizado)
                {
                    string estado = usuario.Activo ? "activado" : "desactivado";
                    Console.WriteLine($"Usuario estado: {estado}, actualizado con éxito.");
                }
                else
                {
                    MostrarError("No se pudo actualizar el estado del usuario.");
                    return;
                }
            }
            else
            {
                Console.WriteLine("Usuario no encontrado.");
            }

            ShowReturnMenu();
        }

        static void DeleteUser()
        {
            Console.Clear();
            Console.WriteLine("== ELIMINAR USUARIO ==");

            if (!LeerLong("Ingresa el ID: ", out long id))
            {
                return;
            }

            Usuario? usuario = _usuarioService.BuscarPorId(id);
            if (usuario == null)
            {
                Console.WriteLine("Usuario no encontrado.");
                ShowReturnMenu();
                return;
            }

            if (_prestamoService.TienePrestamoActivoUsuario(usuario.Id))
            {
                MostrarError("!ADVERTENCIA: No se puede eliminar un usuario con préstamos activos.");
                return;
            }

            Console.WriteLine("\nUsuario encontrado:");
            Console.WriteLine(usuario.ResumenCorto());
            if (!PedirSiNo("¿Seguro que deseas eliminarlo? (si/no): ", out bool confirmar))
            return;
            if (!confirmar)
            {
                Console.WriteLine("\nEliminación cancelada.");
                ShowReturnMenu();
                return;
                }

            bool eliminado = _usuarioService.EliminarUsuario(usuario.Id);
            Console.WriteLine(eliminado ? "\n¡Usuario eliminado con éxito!" : "\nNo se pudo eliminar el usuario.");
            ShowReturnMenu();
        }

        // ==========================================
        // MÓDULO PRÉSTAMOS
        // ==========================================
        static void ShowLoansMenu()
        {
            bool volver = false;
            while (!volver)
            {
                Console.Clear();
                Console.WriteLine(@"
=== MENÚ PRÉSTAMO ===
OPCIÓN:
1. Crear préstamo
2. Lista préstamos
3. Ver detalle de préstamo
4. Registrar devolución
5. Eliminar préstamo
6. Volver a menú
=======================");
                string opcion = LeerTexto("Elegir opción: ");

                switch (opcion)
                {
                    case "1":
                        CreateLoan();
                        break;
                    case "2":
                        ListLoansMenu();
                        break;
                    case "3":
                        ViewLoanDetail();
                        break;
                    case "4":
                        RegisterReturn();
                        break;
                    case "5":
                        DeleteLoan();
                        break;
                    case "6":
                        volver = true;
                        break;
                    default:
                        MostrarError("Opción no válida.");
                        break;
                }
            }
        }

        static void CreateLoan()
        {
            Console.Clear();
            Console.WriteLine("== REGISTRAR PRÉSTAMO ==");

            if (!LeerLong("Ingresar ID usuario: ", out long usuarioId))
            {
                return;
            }

            Usuario? usuario = _usuarioService.BuscarPorId(usuarioId);
            if (usuario == null)
            {
                MostrarError("Usuario no encontrado.");
                return;
            }

            if (!usuario.Activo)
            {
                MostrarError("Usuario desactivado.");
                return;
            }

            if (!LeerLong("Ingresar ID libro: ", out long libroId))
            {
                return;
            }

            Libro? libro = _libroService.BuscarPorId(libroId);
            if (libro == null)
            {
                MostrarError("Libro no encontrado.");
                return;
            }

            if (!libro.Disponible)
            {
                MostrarError("Libro no disponible.");
                return;
            }

            string textoDias = LeerTexto("Días de plazo (Enter para 7 días): ");
            int diasPlazo = 7;
            if (!string.IsNullOrWhiteSpace(textoDias) && (!int.TryParse(textoDias, out diasPlazo) || diasPlazo <= 0))
            {
                MostrarError("Cantidad de días inválida.");
                return;
            }

            try
            {
                bool creado = _prestamoService.CrearPrestamo(libro, usuario, diasPlazo);
                if (creado)
                {
                    Console.WriteLine("\nPréstamo activado.");
                    Console.WriteLine($"Libro: {libro.Titulo} asignado a usuario: {usuario.Nombre}.");
                }
                else
                {
                    MostrarError("No se pudo registrar el préstamo.");
                    return;
                }
            }
            catch (LibroNoDisponibleException ex)
            {
                MostrarError(ex.Message);
                return;
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or SqliteException)
            {
                MostrarError(ex.Message);
                return;
            }

            ShowReturnMenu();
        }

        static void ListLoansMenu()
        {
            bool volver = false;
            while (!volver)
            {
                Console.Clear();
                Console.WriteLine(@"
=== LISTAR PRÉSTAMOS ===
OPCIÓN:
1. TODOS
2. ACTIVOS
3. Cerrados (devueltos)
4. Volver a menú
=========================");
                string opcion = LeerTexto("Elegir opción: ");

                switch (opcion)
                {
                    case "1":
                        ImprimirPrestamos(_prestamoService.ObtenerTodos(), "LISTAR TODOS LOS PRÉSTAMOS");
                        break;
                    case "2":
                        ImprimirPrestamos(_prestamoService.ObtenerActivos(), "LISTAR PRÉSTAMOS ACTIVOS");
                        break;
                    case "3":
                        ImprimirPrestamos(_prestamoService.ObtenerDevueltos(), "LISTAR PRÉSTAMOS DEVUELTOS");
                        break;
                    case "4":
                        volver = true;
                        break;
                    default:
                        MostrarError("Opción no válida.");
                        break;
                }
            }
        }

        static void ViewLoanDetail()
        {
            Console.Clear();
            Console.WriteLine("== DETALLE PRÉSTAMO ==");

            if (!LeerLong("Ingresa el ID: ", out long id))
            {
                return;
            }

            Prestamo? prestamo = _prestamoService.BuscarPorId(id);
            if (prestamo != null)
            {
                Console.WriteLine();
                Console.WriteLine(prestamo.DetalleCompleto());
            }
            else
            {
                Console.WriteLine("Préstamo no encontrado.");
            }

            ShowReturnMenu();
        }

        static void RegisterReturn()
        {
            Console.Clear();
            Console.WriteLine("=== REGISTRAR DEVOLUCIÓN ===");

            if (!LeerLong("Ingresa el ID del préstamo: ", out long idPrestamo))
            {
                return;
            }

            try
            {
                bool devuelto = _prestamoService.RegistrarDevolucion(idPrestamo);
                if (devuelto)
                {
                    Prestamo? prestamo = _prestamoService.BuscarPorId(idPrestamo);
                    string tituloLibro = prestamo != null ? prestamo.LibroTitulo : "Libro";
                    Console.WriteLine("\n¡Devolución registrada con éxito!");
                    Console.WriteLine($"El libro '{tituloLibro}' ha sido marcado nuevamente como disponible.");
                }
                else
                {
                    MostrarError("No se encontró el préstamo o ya fue devuelto.");
                    return;
                }
            }
            catch (SqliteException ex)
            {
                MostrarError($"Error de base de datos al registrar devolución: {ex.Message}");
                return;
            }

            ShowReturnMenu();
        }

        static void DeleteLoan()
        {
            Console.Clear();
            Console.WriteLine("== ELIMINAR PRÉSTAMO ==");

            if (!LeerLong("ID préstamo: ", out long idPrestamo))
            {
                return;
            }

            Prestamo? prestamo = _prestamoService.BuscarPorId(idPrestamo);
            if (prestamo == null)
            {
                Console.WriteLine("No se encontró ningún préstamo con ese ID.");
                ShowReturnMenu();
                return;
            }

            Console.WriteLine("\nPréstamo encontrado:");
            Console.WriteLine(prestamo.ResumenCorto());
            if (!PedirSiNo("¿Seguro que deseas eliminarlo? (si/no): ", out bool confirmar))
            return;
            if (!confirmar)
            {
                Console.WriteLine("\nEliminación cancelada.");
                ShowReturnMenu();
                return;
                }

            bool eliminado = _prestamoService.EliminarPrestamo(prestamo.Id);
            Console.WriteLine(eliminado ? "\n¡Registro de préstamo eliminado con éxito!" : "\nNo se pudo eliminar el préstamo.");
            ShowReturnMenu();
        }

        // ==========================================
        // MENÚ BÚSQUEDAS Y REPORTES
        // ==========================================
        static void ShowSearchReportsMenu()
        {
            bool volver = false;
            while (!volver)
            {
                Console.Clear();
                Console.WriteLine(@"
=== BÚSQUEDAS POR CRITERIO Y REPORTES ===
1. Buscar libro
2. Buscar usuario
3. Reportes
4. Volver a menú principal
=========================================");
                string opcion = LeerTexto("Elegir opción: ");

                switch (opcion)
                {
                    case "1":
                        SearchBook();
                        break;
                    case "2":
                        SearchUser();
                        break;
                    case "3":
                        ReportsMenu();
                        break;
                    case "4":
                        volver = true;
                        break;
                    default:
                        MostrarError("Opción no válida.");
                        break;
                }
            }
        }

        static void SearchBook()
        {
            Console.Clear();
            Console.WriteLine(@"
=== BUSCAR LIBRO ===
1. Buscar por ID
2. Buscar por Título
3. Buscar por Autor
4. Buscar por Categoría
5. Ordenar libros por año
====================");

            List<Libro> listaLibros = _libroService.ObtenerTodos();
            if (listaLibros.Count == 0)
            {
                Console.WriteLine("\n[AVISO]: No hay ningún libro registrado en el sistema actualmente.");
                ShowReturnMenu();
                return;
            }

            string opcion = LeerTexto("Elegir opción: ");
            List<Libro> resultados = new List<Libro>();

            switch (opcion)
            {
                case "1":
                    if (!LeerLong("Ingresar por ID: ", out long id))
                    {
                        return;
                    }
                    Libro? porId = _libroService.BuscarPorId(id);
                    if (porId != null) resultados.Add(porId);
                    break;
                case "2":
                    resultados = _libroService.BuscarPorTitulo(LeerTexto("Ingresar por Título: "));
                    break;
                case "3":
                    resultados = _libroService.BuscarPorAutor(LeerTexto("Ingresar por Autor: "));
                    break;
                case "4":
                    string cat = LeerTexto("Ingresar la Categoría: ");
                    resultados = listaLibros
                        .Where(l => (l.Categoria ?? string.Empty).Contains(cat, StringComparison.OrdinalIgnoreCase))
                        .ToList();
                    break;
                case "5":
                    resultados = _libroService.OrdenarPorAnio();
                    break;
                default:
                    MostrarError("Opción no válida.");
                    return;
            }

            ImprimirLibros(resultados, "RESULTADOS DE BÚSQUEDA", soloDetalle: true);
        }

        static void SearchUser()
        {
            Console.Clear();
            Console.WriteLine(@"
=== 4.2 BUSCAR USUARIO ===
1. Buscar por ID
2. Buscar por Nombre
3. Ordenar por Nombre
============================");

            List<Usuario> listaUsuarios = _usuarioService.ObtenerTodos();
            if (listaUsuarios.Count == 0)
            {
                Console.WriteLine("\n[AVISO]: No hay ningún usuario registrado en el sistema actualmente.");
                ShowReturnMenu();
                return;
            }

            string opcion = LeerTexto("Seleccionar opción: ");
            List<Usuario> resultados = new List<Usuario>();

            if (opcion == "1")
            {
                if (!LeerLong("Ingresa el ID: ", out long id))
                {
                    return;
                }
                Usuario? porId = _usuarioService.BuscarPorId(id);
                if (porId != null) resultados.Add(porId);
            }
            else if (opcion == "2")
            {
                resultados = _usuarioService.BuscarPorNombre(LeerTexto("Ingresa el Nombre: "));
            }
            else if (opcion == "3")
            {
                resultados = _usuarioService.OrdenarPorNombre();
            }
            else
            {
                MostrarError("Opción no válida.");
                return;
            }

            Console.WriteLine();
            if (resultados.Count > 0)
            {
                foreach (Usuario usuario in resultados)
                {
                    Console.WriteLine(usuario.DetalleCompleto());
                }
            }
            else
            {
                Console.WriteLine("[RESULTADO]: No se encontró ningún usuario con ese criterio.");
            }

            ShowReturnMenu();
        }

        static void ReportsMenu()
        {
            bool volver = false;
            while (!volver)
            {
                Console.Clear();
                Console.WriteLine(@"
=== MENÚ DE REPORTES ===
1. Préstamos por usuario
2. Préstamos por libro
3. Préstamos vencidos
4. Resumen general
5. Ordenar por fecha límite
6. Volver
========================");
                string opcion = LeerTexto("Seleccionar opción: ");

                switch (opcion)
                {
                    case "1":
                        ReportByUser();
                        break;
                    case "2":
                        ReportByBook();
                        break;
                    case "3":
                        ImprimirPrestamos(_prestamoService.ObtenerVencidos(), "REPORTE: PRÉSTAMOS VENCIDOS");
                        break;
                    case "4":
                        ReportSummary();
                        break;
                    case "5":
                        ImprimirPrestamos(_prestamoService.OrdenarPorFechaLimite(), "REPORTE: PRÉSTAMOS POR FECHA LÍMITE");
                        break;
                    case "6":
                        volver = true;
                        break;
                    default:
                        MostrarError("Opción no válida.");
                        break;
                }
            }
        }

        static void ReportByUser()
        {
            Console.Clear();
            Console.WriteLine("=== REPORTE: PRÉSTAMOS POR USUARIO ===");

            if (!LeerLong("Ingresa el ID del usuario: ", out long usuarioId))
            {
                return;
            }

            Usuario? usuario = _usuarioService.BuscarPorId(usuarioId);
            if (usuario == null)
            {
                Console.WriteLine("\nUsuario no encontrado.");
                ShowReturnMenu();
                return;
            }

            List<Prestamo> prestamosUsuario = _prestamoService.ObtenerTodos()
                .Where(p => p.UsuarioId == usuario.Id)
                .ToList();

            Console.WriteLine($"\nUsuario: {usuario.Nombre} ({usuario.Id}) - Total préstamos: {prestamosUsuario.Count}");
            if (prestamosUsuario.Count > 0)
            {
                foreach (Prestamo prestamo in prestamosUsuario)
                {
                    Console.WriteLine(prestamo.DetalleCompleto());
                }
            }
            else
            {
                Console.WriteLine($"El usuario '{usuario.Nombre}' no tiene préstamos registrados.");
            }

            ShowReturnMenu();
        }

        static void ReportByBook()
        {
            Console.Clear();
            Console.WriteLine("=== REPORTE: PRÉSTAMOS POR LIBRO ===");

            if (!LeerLong("Ingresa el ID del libro: ", out long libroId))
            {
                return;
            }

            Libro? libro = _libroService.BuscarPorId(libroId);
            if (libro == null)
            {
                Console.WriteLine("\nLibro no encontrado.");
                ShowReturnMenu();
                return;
            }

            List<Prestamo> prestamosLibro = _prestamoService.ObtenerTodos()
                .Where(p => p.LibroId == libro.Id)
                .ToList();

            Console.WriteLine($"\nLibro: {libro.Titulo} ({libro.Id}) - Total préstamos: {prestamosLibro.Count}");
            if (prestamosLibro.Count > 0)
            {
                foreach (Prestamo prestamo in prestamosLibro)
                {
                    Console.WriteLine(prestamo.DetalleCompleto());
                }
            }
            else
            {
                Console.WriteLine($"El libro '{libro.Titulo}' no tiene préstamos registrados.");
            }

            ShowReturnMenu();
        }

        static void ReportSummary()
        {
            Console.Clear();
            Console.WriteLine("=== REPORTE: RESUMEN GENERAL ===");

            int totalLibros = _libroService.TotalLibros();
            int disponibles = _libroService.LibrosDisponibles();
            int prestados = _libroService.LibrosPrestados();
            int totalUsuarios = _usuarioService.TotalUsuarios();
            int totalPrestamos = _prestamoService.TotalPrestamos();
            int prestamosActivos = _prestamoService.PrestamosActivos();
            int prestamosDevueltos = _prestamoService.PrestamosDevueltos();
            int prestamosVencidos = _prestamoService.PrestamosVencidos();
            double promedioDias = _prestamoService.PromedioDiasPrestamo();

            Console.WriteLine($@"
--------------------------------------------------
Total de libros en sistema: {totalLibros}
- Libros disponibles:       {disponibles}
- Libros prestados:         {prestados}

Total de usuarios:          {totalUsuarios}
Total de préstamos:         {totalPrestamos}
- Préstamos activos:        {prestamosActivos}
- Préstamos devueltos:      {prestamosDevueltos}
- Préstamos vencidos:       {prestamosVencidos}
- Promedio días préstamo:   {promedioDias:F1}
--------------------------------------------------");

            ShowReturnMenu();
        }

        // ==========================================
        // PERSISTENCIA SQLITE Y SALIDA
        // ==========================================
        static void ShowSaveDataMenu()
        {
            bool volver = false;
            while (!volver)
            {
                Console.Clear();
                Console.WriteLine(@"
=== ESTADO DE DATOS (SQLITE) ===
1. Ver resumen en SQLite
2. Cargar datos de prueba
3. Volver al menú principal
================================");
                string opcion = LeerTexto("Selecciona una opción: ");

                switch (opcion)
                {
                    case "1":
                        ShowSqliteStatus();
                        break;
                    case "2":
                        CargarDatosPrueba();
                        break;
                    case "3":
                        volver = true;
                        break;
                    default:
                        MostrarError("Opción no válida.");
                        break;
                }
            }
        }

        static void ShowSqliteStatus()
        {
            Console.Clear();
            Console.WriteLine("=== RESUMEN EN SQLITE ===");
            Console.WriteLine($"\nLibros: {_libroService.TotalLibros()} | Usuarios: {_usuarioService.TotalUsuarios()} | Préstamos: {_prestamoService.TotalPrestamos()}");
            Console.WriteLine("Los datos se guardan automáticamente en SQLite.");
            ShowReturnMenu();
        }

        static void CargarDatosPrueba()
        {
            Console.Clear();
            Console.WriteLine("=== CARGAR DATOS DE PRUEBA ===");

            try
            {
                Libro libro1 = new Libro("978-0132350884", "Clean Code", "Robert C. Martin", "Ingeniería de Software", 2008)
                {
                    Disponible = true
                };
                Libro libro2 = new Libro("978-0307474728", "Cien años de soledad", "Gabriel García Márquez", "Literatura", 1967)
                {
                    Disponible = true
                };
                Libro libro3 = new Libro("978-0156012195", "El Principito", "Antoine de Saint-Exupéry", "Fantasía", 1943)
                {
                    Disponible = true
                };

                libro1.Id = _libroService.AgregarLibro(libro1);
                libro2.Id = _libroService.AgregarLibro(libro2);
                libro3.Id = _libroService.AgregarLibro(libro3);

                Usuario usuario1 = new Usuario("1001001001", "Raúl Girardo", "raul@gmail.com", "3001234567")
                {
                    Activo = true
                };
                Usuario usuario2 = new Usuario("1002002002", "Juan", "juanin@gmail.com", "3034876643")
                {
                    Activo = true
                };

                usuario1.Id = _usuarioService.AgregarUsuario(usuario1);
                usuario2.Id = _usuarioService.AgregarUsuario(usuario2);

                _prestamoService.CrearPrestamo(libro1, usuario1, 7);

                Console.WriteLine("\nDatos de prueba cargados correctamente.");
            }
            catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
            {
                Console.WriteLine("\n[AVISO]: Algunos registros de prueba ya existían en la base de datos.");
            }
            catch (LibroNoDisponibleException ex)
            {
                Console.WriteLine($"\n[AVISO]: {ex.Message}");
            }

            ShowReturnMenu();
        }

        static void ConfirmExitAndSave()
        {
            Console.Clear();
            Console.WriteLine("=== SALIDA DEL SISTEMA ===");

            int totalLibros = _libroService.TotalLibros();
            int totalUsuarios = _usuarioService.TotalUsuarios();
            int totalPrestamos = _prestamoService.TotalPrestamos();

            Console.WriteLine($@"
==================================================
        RECIBO DE CIERRE (SQLITE)
==================================================
 Estado: Datos persistidos en SQLite.
- Libros registrados:   {totalLibros}
- Usuarios registrados: {totalUsuarios}
- Préstamos registrados:{totalPrestamos}
==================================================
¡Hasta pronto!");
        }

        // =========================================================================
        // 7. COMPARACIÓN ARRAY vs LIST<T> (EV08)
        // Ejemplo usando Array y el mismo ejemplo usando List<T>, con explicación
        // técnica en comentarios. No requiere carpetas adicionales en el proyecto.
        // =========================================================================
        static void CompararArrayVsList()
        {
            Console.Clear();
            Console.WriteLine("=== COMPARACIÓN ARRAY vs LIST<T> ===");

            // 1) EJEMPLO USANDO ARRAY (tamaño fijo definido al instanciar)
            // Un array tiene longitud fija desde su creación: aquí reservamos 3 posiciones.
            // Ventaja: acceso directo por índice muy rápido y estructura simple.
            // Limitación: si quieres agregar un 4.º elemento, no puedes "hacerlo crecer"
            // directamente; si accedes o asignas fuera de rango (índice >= Length),
            // C# lanza IndexOutOfRangeException.
            string[] codigosLibrosArray = new string[3];
            codigosLibrosArray[0] = "LIB-101";
            codigosLibrosArray[1] = "LIB-102";
            codigosLibrosArray[2] = "LIB-103";

            Console.WriteLine($"\n[Array] Tamaño fijo (Length = {codigosLibrosArray.Length}):");
            for (int i = 0; i < codigosLibrosArray.Length; i++)
            {
                Console.WriteLine($"  - Índice {i}: {codigosLibrosArray[i]}");
            }

            // 2) MISMO EJEMPLO USANDO LIST<T> (colección dinámica genérica)
            // List<T> gestiona internamente un arreglo y lo redimensiona automáticamente
            // cuando agregas o quitas elementos.
            // Ventaja: permite Add(), Remove(), Count, Sort() y búsquedas sin fijar
            // un tamaño rígido de antemano (por eso se usa en LibroService,
            // UsuarioService y PrestamoService).
            // Limitación: tiene una ligera sobrecarga al redimensionar cuando crece.
            List<string> codigosLibrosLista = new List<string>
            {
                "LIB-101",
                "LIB-102",
                "LIB-103"
            };
            codigosLibrosLista.Add("LIB-104"); // Crece dinámicamente sin error de tamaño fijo

            Console.WriteLine($"\n[List<string>] Colección dinámica (Count = {codigosLibrosLista.Count}):");
            foreach (string codigo in codigosLibrosLista)
            {
                Console.WriteLine($"  - Elemento: {codigo}");
            }

            Console.WriteLine("\nEjemplo de Array vs List<T> ejecutado. Revisa los comentarios en el código para el detalle técnico.");
            ShowReturnMenu();
        }

        // ==========================================
        // AUXILIARES DE CONSOLA
        // ==========================================
        static string LeerTexto(string mensaje)
        {
            Console.Write(mensaje);
            return (Console.ReadLine() ?? string.Empty).Trim();
        }

        static bool LeerLong(string mensaje, out long valor)
        {
            string texto = LeerTexto(mensaje);
            if (!long.TryParse(texto, out valor) || valor <= 0)
            {
                MostrarError("Debe ingresar un ID numérico válido mayor que 0.");
                valor = 0;
                return false;
            }

            return true;
        }

        static void MostrarError(string mensaje)
        {
            Console.WriteLine($"\n[ERROR]: {mensaje}");
            ShowReturnMenu();
        }

        static void ShowReturnMenu()
        {
            Console.WriteLine("\nVolver al menú anterior");
            Console.Write("Presiona cualquier tecla: ");
            Console.ReadKey(true);
        }

        static void ImprimirLibros(List<Libro> libros, string titulo, bool soloDetalle)
        {
            Console.Clear();
            Console.WriteLine($"=== {titulo} ===");

            if (libros.Count == 0)
            {
                Console.WriteLine("\n[AVISO]: No hay libros para mostrar.");
            }
            else
            {
                Console.WriteLine();
                foreach (Libro libro in libros)
                {
                    Console.WriteLine(soloDetalle ? libro.DetalleCompleto() : libro.ResumenCorto());
                }
            }

            ShowReturnMenu();
        }

        static void ImprimirPrestamos(List<Prestamo> prestamos, string titulo)
        {
            Console.Clear();
            Console.WriteLine($"=== {titulo} ===");

            if (prestamos.Count == 0)
            {
                Console.WriteLine("\n[AVISO]: No hay préstamos para mostrar.");
            }
            else
            {
                Console.WriteLine();
                foreach (Prestamo prestamo in prestamos)
                {
                    Console.WriteLine(prestamo.DetalleCompleto());
                }
            }

            ShowReturnMenu();
        }
        static bool PedirSiNo(string mensaje, out bool valor)
        {
    Console.Write(mensaje);
    string r = (Console.ReadLine() ?? "").Trim().ToLower();
    if (r == "si")
    {
        valor = true;
        return true;
    }

    if (r == "no")
    {
        valor = false;
        return true;
    }

    Console.WriteLine("\n[AVISO]: Escribir si o no.");
    ShowReturnMenu();
    valor = false;
    return false;
    }
    }
}