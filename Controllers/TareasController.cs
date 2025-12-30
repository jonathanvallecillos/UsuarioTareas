using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UsuarioTareasAPI.Data;
using UsuarioTareasAPI.DTOs;
using UsuarioTareasAPI.Models;

namespace UsuarioTareasAPI.Controllers
{
    [ApiController]
    [Route("api/tareas")]
    public class TareasController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TareasController(AppDbContext context)
        {
            _context = context;
        }

        // Crear tarea para usuario
        [HttpPost("{usuarioId}")]
        public async Task<IActionResult> Create(int usuarioId, CrearTareaDto dto)
        {
            var usuarioExiste = await _context.Usuarios.AnyAsync(u => u.Id == usuarioId);
            if (!usuarioExiste)
                return NotFound("El usuario no existe");

            var tarea = new UsuarioTareas
            {
                Titulo = dto.Titulo,
                Completada = dto.Completada,
                UsuarioId = usuarioId,
            };

            _context.Tareas.Add(tarea);
            await _context.SaveChangesAsync();

            var result = new TareaDto
            {
                Id = tarea.Id,
                Titulo = tarea.Titulo,
                Completada = tarea.Completada,
            };

            return CreatedAtAction(nameof(GetByUser), new { usuarioId }, result);
        }

        // Listar tareas de un usuario
        [HttpGet("usuario/{usuarioId}")]
        public async Task<IActionResult> GetByUser(int usuarioId)
        {
            var tareas = await _context
                .Tareas.Where(t => t.UsuarioId == usuarioId)
                .Select(t => new TareaDto
                {
                    Id = t.Id,
                    Titulo = t.Titulo,
                    Completada = t.Completada,
                })
                .ToListAsync();

            return Ok(tareas);
        }

        // Cambiar estado
        [HttpPatch("{tareaId}")]
        public async Task<IActionResult> UpdateStatus(int tareaId, ActualizarEstadoTareaDto dto)
        {
            var tarea = await _context.Tareas.FindAsync(tareaId);
            if (tarea == null)
                return NotFound();

            tarea.Completada = dto.Completada;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // Eliminar tarea
        [HttpDelete("{tareaId}")]
        public async Task<IActionResult> Delete(int tareaId)
        {
            var tarea = await _context.Tareas.FindAsync(tareaId);
            if (tarea == null)
                return NotFound();

            _context.Tareas.Remove(tarea);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
