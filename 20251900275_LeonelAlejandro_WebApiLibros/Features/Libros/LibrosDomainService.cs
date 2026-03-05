using _20251900275_LeonelAlejandro_WebApiLibros.Entities;

namespace _20251900275_LeonelAlejandro_WebApiLibros.Features.Libros
{
    public class LibrosDomainService
        {
            public bool ValidarLibro(string titulo, string isbn, decimal precio)
            {
                // El título no puede estar vacío
                if (string.IsNullOrWhiteSpace(titulo)) return false;

                // El ISBN debe tener al menos 10 caracteres
                if (isbn.Length < 10) return false;

                // El precio debe ser mayor a 0
                if (precio <= 0) return false;

                return true;
            }
        }

}


