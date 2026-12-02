 📚 Sistema de Gestión de Biblioteca (Consola C# / .NET + SQLite)

**Aprendiz / Autor:** Emmanuel Sierra Holguín  
**Ficha:** 3412768  
**Curso:** Desarrollo C#  
**Instructor:** Carlos Navia  

---

## 🎯 Descripción General del Proyecto

Sistema de gestión bibliotecaria por consola desarrollado en **C# (.NET)** con arquitectura en capas (**Models**, **Repositories**, **Services**, **Data** y **Program.cs**), persistencia local en **SQLite** (`biblioteca.db`) mediante transacciones y control de versiones con **Git Flow** (`main`, `develop`, `feature/*` y `release/1.1.0` con tag `v1.1.0`).

---

## 🛠️ Tecnologías y Herramientas Utilizadas

- **Lenguaje y Framework:** C# (.NET)
- **Base de Datos:** SQLite (`Microsoft.Data.Sqlite`)
- **Inspección de BD:** DB Browser for SQLite
- **Entorno de Desarrollo:** Visual Studio Code
- **Control de Versiones:** Git & GitHub (Git Flow)

---

## 📁 Estructura del Proyecto

```text
└── 📁 proyecto-libreria
    └── 📁 BibliotecaMenu
        ├── 📁 Data/
        │   └── 📄 Database.cs
        ├── 📁 Models/
        │   ├── 📄 EstadoPrestamo.cs
        │   ├── 📄 Libro.cs
        │   ├── 📄 Prestamo.cs
        │   └── 📄 Usuario.cs
        ├── 📁 Repositories/
        │   ├── 📄 ILibroRepository.cs
        │   ├── 📄 LibroRepository.cs
        │   ├── 📄 IUsuarioRepository.cs
        │   ├── 📄 UsuarioRepository.cs
        │   ├── 📄 IPrestamoRepository.cs
        │   └── 📄 PrestamoRepository.cs
        ├── 📁 Services/
        │   ├── 📄 LibroService.cs
        │   ├── 📄 UsuarioService.cs
        │   └── 📄 PrestamoService.cs
        ├── 📄 BibliotecaMenu.csproj
        └── 📄 Program.cs
    ├── 📄 .gitignore
    └── 📄 README.md
```

---

## 🗄️ Persistencia e Integridad en SQLite

- **Ubicación de la base de datos:** `C:\Users\<Usuario>\AppData\Local\BibliotecaMenu\biblioteca.db` (creada e inicializada automáticamente al arrancar).
- **Integridad de datos y validaciones:**
  - Restricción `UNIQUE` en `isbn` y control de errores de SQLite (`SqliteException` con código 19) para evitar duplicados o romper el historial de préstamos (`FOREIGN KEY`) al eliminar libros.
  - Transacciones al registrar devoluciones para actualizar el estado del préstamo (`Devuelto`) y devolver la disponibilidad del libro de forma consistente.
  - Confirmaciones estrictas (`PedirSiNo`) en acciones críticas como eliminación o reinicio de datos.

---

## 🧭 Funcionalidades en Consola

- **Libros:** Registrar, listar (todos, disponibles, prestados), consultar detalle por ID, actualizar y eliminar (con control de préstamos activos/asociados y retorno de menú).
- **Usuarios:** Registrar, listar, consultar detalle, actualizar estado/datos y eliminar.
- **Préstamos:** Crear préstamos, listar (todos, activos, devueltos, vencidos), consultar detalle y registrar devoluciones.
- **Búsquedas, Reportes y Datos:** Búsquedas por criterios, reportes/ordenamientos, resumen en SQLite, carga de datos de prueba y salida controlada.

---

## 🌿 Flujo de Trabajo con Git Flow

- `main`: rama estable de releases (etiquetada con `v1.1.0`).
- `develop`: rama de integración continua del desarrollo.
- `feature/*`: ramas para funcionalidades y correcciones puntuales.
- `release/1.1.0`: rama de preparación de versión integrada en `main` y `develop` antes de etiquetar `v1.1.0`.

---

## ▶️ Ejecución del Proyecto

```bash
cd proyecto-libreria/BibliotecaMenu
dotnet run
```