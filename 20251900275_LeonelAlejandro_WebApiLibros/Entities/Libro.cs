namespace _20251900275_LeonelAlejandro_WebApiLibros.Entities
{
    public class Libro
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Autor { get; set; } = string.Empty;
        public string Isbn { get; set; } = string.Empty; 
        public decimal Precio { get; set; }
    }
}
