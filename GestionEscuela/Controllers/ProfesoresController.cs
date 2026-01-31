using Microsoft.AspNetCore.Mvc;
using GestionEscuela.Models;

namespace GestionEscuela.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProfesoresController : ControllerBase
    {
        public static List<Profesor> listaProfesores = new List<Profesor>
        {
            new Profesor { Profesor_id = 1, Nombre = "Luis", Apellido = "Llerena", Especialidad = "Software", Email = "profe@uniandes.edu.ec" }
        };

        [HttpGet]
        public IActionResult ObtenerProfesores()
        {
            return Ok(listaProfesores);
        }

        [HttpPost]
        public IActionResult GuardarProfesor(Profesor nuevo)
        {
            // 1. Validar ID duplicado
            if (listaProfesores.Any(p => p.Profesor_id == nuevo.Profesor_id))
            {
                return BadRequest("¡Error! Ese ID de profesor ya existe.");
            }

            // 2. Validar Nombre y Apellido duplicado
            if (listaProfesores.Any(p => p.Nombre.ToLower() == nuevo.Nombre.ToLower() && p.Apellido.ToLower() == nuevo.Apellido.ToLower()))
            {
                return BadRequest("¡Error! Ya existe un profesor con ese Nombre y Apellido.");
            }

            if (nuevo.Profesor_id <= 0) return BadRequest("El ID debe ser mayor a 0");

            listaProfesores.Add(nuevo);
            return Ok("Profesor guardado con éxito");
        }
    }
}