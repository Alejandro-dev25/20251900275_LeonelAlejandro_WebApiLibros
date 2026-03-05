using _20251900275_LeonelAlejandro_WebApiLibros.Entities;
using _20251900275_LeonelAlejandro_WebApiLibros.Features.Libros;
using Microsoft.AspNetCore.Mvc;

namespace _20251900275_LeonelAlejandro_WebApiLibros.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LibrosController : ControllerBase
    {
        private readonly LibrosAppService _service;
        private readonly LibrosDomainService _domainService;

        public LibrosController(LibrosAppService service, LibrosDomainService domainService)
        {
            _service = service;
            _domainService = domainService;
        }

        [HttpGet] // Listar todos
        public IActionResult Get() => Ok(_service.Listar());

        [HttpGet("{id}")] // Obtener por Id
        public IActionResult GetById(int id)
        {
            var libro = _service.ObtenerPorId(id);
            return libro == null ? NotFound("Libro no encontrado") : Ok(libro);
        }

        [HttpPost] // Agregar nuevo
        public IActionResult Post([FromBody] Libro libro)
        {
            if (!_domainService.ValidarLibro(libro.Titulo, libro.Isbn , libro.Precio))
                return BadRequest("Datos inválidos: El título es obligatorio y el ISBN debe tener al menos 10 caracteres.");

            _service.Agregar(libro);
            return Ok("Libro registrado exitosamente");
        }

        [HttpPut] // Actualizar existente
        public IActionResult Put([FromBody] Libro libro)
        {
            var existe = _service.ObtenerPorId(libro.Id);
            if (existe == null) return NotFound("El libro a actualizar no existe");

            _service.Eliminar(libro.Id); 
            _service.Agregar(libro);
            return Ok("Libro actualizado");
        }

        [HttpDelete("{id}")] // Borrar
        public IActionResult Delete(int id)
        {
            _service.Eliminar(id);
            return Ok("Libro eliminado");
        }
    }
}

