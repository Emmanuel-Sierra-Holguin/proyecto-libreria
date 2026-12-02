using System;
using System.IO;
using Microsoft.Data.Sqlite;

namespace BibliotecaMenu.Data
{
    public class Database
    {
        private readonly string _connectionString;
        public Database(){
            string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            string carpetaApp = Path.Combine(localAppData, "BibliotecaMenu");
            Directory.CreateDirectory(carpetaApp);
            
            string rutaDB = Path.Combine(carpetaApp, "biblioteca.db");
            
            var builder = new SqliteConnectionStringBuilder
            {
                DataSource = rutaDB,
                Mode = SqliteOpenMode.ReadWriteCreate,
                ForeignKeys = true
            };

            _connectionString = builder.ToString();
        }

        public SqliteConnection GetConnection()
        {
            var connection = new SqliteConnection(_connectionString);
            try
            {
                 connection.Open();
                 return connection;
            }
            catch
            {
                connection.Dispose();
                throw;
            }
        }

        public void Initialize()
        {
          string libro = @"
          CREATE TABLE IF NOT EXISTS libros (
          id INTEGER PRIMARY KEY,
          isbn TEXT NOT NULL UNIQUE,
          titulo TEXT NOT NULL CHECK(length(trim(titulo)) > 0),
          autor TEXT NOT NULL,
          categoria TEXT NOT NULL,
          anio INTEGER NOT NULL CHECK(anio > 0),
          disponible INTEGER NOT NULL DEFAULT 1 CHECK(disponible IN (0, 1))
          ) STRICT;";

          string usuario = @"
          CREATE TABLE IF NOT EXISTS usuarios (
          id INTEGER PRIMARY KEY,
          documento TEXT NOT NULL UNIQUE CHECK(length(trim(documento)) > 0),
          nombre TEXT NOT NULL CHECK(length(trim(nombre)) > 0),
          correo TEXT NOT NULL DEFAULT '',
          telefono TEXT NOT NULL DEFAULT '',
          activo INTEGER NOT NULL DEFAULT 1 CHECK(activo IN (0, 1))
          ) STRICT;";

          string prestamos = @"
          CREATE TABLE IF NOT EXISTS prestamos (
          id INTEGER PRIMARY KEY,
          libro_id INTEGER NOT NULL,
          usuario_id INTEGER NOT NULL,
          fecha_prestamo TEXT NOT NULL,
          fecha_limite TEXT NOT NULL,
          fecha_devolucion TEXT,
          estado TEXT NOT NULL DEFAULT 'activo',
          FOREIGN KEY (libro_id) REFERENCES libros(id),
          FOREIGN KEY (usuario_id) REFERENCES usuarios(id)
          ) STRICT;";

          using var connection = GetConnection();
          using var command = connection.CreateCommand();
          command.CommandText = $"{libro}\n{usuario}\n{prestamos}";
          command.ExecuteNonQuery();
        }


    }
}