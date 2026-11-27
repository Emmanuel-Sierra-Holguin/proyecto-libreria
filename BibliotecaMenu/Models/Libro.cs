using System;

namespace BibliotecaMenu.Models
{
    public class Libro
    {
        

        //PROPIEDADES
        public long Id {get; set;}
        public string Isbn { get; set; } = string.Empty;
        public string Titulo {get; set;} = string.Empty;
        public string Autor {get; set;} = string.Empty;
        public string Categoria {get; set;} = string.Empty;
        public int Anio {get; set;}
        public bool Disponible {get; set;} = true;
        
        // CONSTRUCTOR VACIO
        public Libro()
        {
        }

        //CONSTRUCTOR COMPLETO
        public Libro(string isbn, string titulo, string autor, string categoria, int anio )
        {
            
            Isbn = isbn;
            Titulo = titulo;
            Autor = autor;
            Categoria = categoria;
            Anio = anio;
            Disponible = true;
        }

        //METODOS 
        public string ResumenCorto()
        {
            string estadoTexto = Disponible ? "Disponible" : "Prestado";
            return $"[{Id}] {Titulo} - {Autor} ({estadoTexto})";
        }
        public string DetalleCompleto()
        {
            string estadoTexto = Disponible ? "Si" : "No";
            return $@"
  ===========================
  DETALLE COMPLETO DE LIBRO
  ===========================
  - ID: {Id}
  - Isbn: {Isbn}
  - Titulo: {Titulo}
  - Autor: {Autor}
  - Categoria: {Categoria}
  - Año: {Anio}
  - Disponible: {estadoTexto}
    ===========================
";
        }

        public override string ToString()
        {
            return ResumenCorto();
        }
    }
}