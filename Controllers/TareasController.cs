using Microsoft.AspNetCore.Mvc;
using GestionTareasAPI.Models;

namespace GestionTareasAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TareasController : ControllerBase
    {
        // Simulación de base de datos en memoria
        private static List<Tarea> _tareas = new List<Tarea>();
        private static int _nextId = 1;

        // 1. GET: /api/tareas
        [HttpGet]
        public ActionResult<IEnumerable<Tarea>> GetTareas()
        {
            return Ok(_tareas);
        }

        // 2. POST: /api/tareas
        [HttpPost]
        public ActionResult<Tarea> CrearTarea([FromBody] Tarea nuevaTarea)
        {
            nuevaTarea.Id = _nextId++;
            _tareas.Add(nuevaTarea);
            return CreatedAtAction(nameof(GetTareas), new { id = nuevaTarea.Id }, nuevaTarea);
        }

        // 3. PUT: /api/tareas/{id}
        [HttpPut("{id}")]
        public IActionResult EditarTarea(int id, [FromBody] Tarea tareaActualizada)
        {
            var tarea = _tareas.FirstOrDefault(t => t.Id == id);
            if (tarea == null) return NotFound();

            tarea.Title = tareaActualizada.Title;
            tarea.Description = tareaActualizada.Description;

            return NoContent();
        }

        // 4. DELETE: /api/tareas/{id}
        [HttpDelete("{id}")]
        public IActionResult EliminarTarea(int id)
        {
            var tarea = _tareas.FirstOrDefault(t => t.Id == id);
            if (tarea == null) return NotFound();

            _tareas.Remove(tarea);
            return NoContent();
        }

        // 5. PATCH: /api/tareas/{id}/completar
        [HttpPatch("{id}/completar")]
        public IActionResult CompletarTarea(int id)
        {
            var tarea = _tareas.FirstOrDefault(t => t.Id == id);
            if (tarea == null) return NotFound();

            tarea.IsCompleted = true;
            return Ok(tarea);
        }
    }
}