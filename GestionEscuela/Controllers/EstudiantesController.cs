using Microsoft.AspNetCore.Mvc;
using GestionEscuela.Models;

namespace GestionEscuela.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EstudiantesController : ControllerBase
    {
        public static List<Estudiante> listaEstudiantes = new List<Estudiante>
        {
            new Estudiante { Estudiante_id = 1, Nombre = "Ejemplo", Apellido = "Inicial", Grado = "Sexto", Fecha_nacimiento = DateTime.Now }
        };

        [HttpGet]
        public IActionResult ObtenerEstudiantes()
        {
            return Ok(listaEstudiantes);
        }

        [HttpPost]
        public IActionResult GuardarEstudiante(Estudiante nuevo)
        {
            // 1. Validar ID duplicado
            if (listaEstudiantes.Any(e => e.Estudiante_id == nuevo.Estudiante_id))
            {
                return BadRequest("¡Error! Ese ID ya existe.");
            }

            // 2. Validar Nombre y Apellido duplicado
            if (listaEstudiantes.Any(e => e.Nombre.ToLower() == nuevo.Nombre.ToLower() && e.Apellido.ToLower() == nuevo.Apellido.ToLower()))
            {
                return BadRequest("¡Error! Ya existe un estudiante con ese Nombre y Apellido.");
            }

            if (nuevo.Estudiante_id <= 0) return BadRequest("El ID debe ser mayor a 0");

            listaEstudiantes.Add(nuevo);
            return Ok("Estudiante guardado con éxito");
        }
    }
}