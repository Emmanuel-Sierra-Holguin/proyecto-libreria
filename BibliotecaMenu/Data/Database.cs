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


    }
}