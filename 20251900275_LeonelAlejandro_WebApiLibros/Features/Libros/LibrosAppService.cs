using _20251900275_LeonelAlejandro_WebApiLibros.Entities;

namespace _20251900275_LeonelAlejandro_WebApiLibros.Features.Libros
{
    public class LibrosAppService
    {
        private readonly List<Libro> _libros = new()
        {
            new Libro { Id = 1, Titulo = "El Quijote", Autor = "Cervantes", Isbn = "1234567890", Precio = 25.50m },
            new Libro { Id = 2, Titulo = "Cien años de soledad", Autor = "García Márquez", Isbn = "0987654321", Precio = 30.00m },
            new Libro { Id = 3, Titulo = "1984", Autor = "George Orwell", Isbn = "1122334455", Precio = 15.00m },
            new Libro { Id = 4, Titulo = "El Principito", Autor = "Antoine", Isbn = "5544332211", Precio = 10.00m },
            new Libro { Id = 5, Titulo = "Rayuela", Autor = "Julio Cortázar", Isbn = "6677889900", Precio = 20.00m }
        };

        public List<Libro> Listar() => _libros;
        public Libro? ObtenerPorId(int id) => _libros.FirstOrDefault(l => l.Id == id);
        public void Agregar(Libro libro) => _libros.Add(libro);
        public void Eliminar(int id) => _libros.RemoveAll(l => l.Id == id);
    }
}
