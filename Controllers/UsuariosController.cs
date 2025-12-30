using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UsuarioTareasAPI.Data;
using UsuarioTareasAPI.DTOs;
using UsuarioTareasAPI.Models;

namespace UsuarioTareasAPI.Controllers
{
    [ApiController]
    [Route("api/usuarios")]
    public class UsuariosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public UsuariosController(AppDbContext context)
        {
            _context = context;
        }

        // Crear usuario
        [HttpPost]
        public async Task<IActionResult> Create(CrearUsuarioDto dto)
        {
            var usuario = new Usuario { Nombre = dto.Nombre, Email = dto.Email };

            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();

            var result = new UsuarioDto
            {
                Id = usuario.Id,
                Nombre = usuario.Nombre,
                Email = usuario.Email,
            };

            return CreatedAtAction(nameof(GetById), new { id = usuario.Id }, result);
        }

        // Obtener usuario
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var usuario = await _context
                .Usuarios.Include(u => u.Tareas)
                .Where(u => u.Id == id)
                .Select(u => new UsuarioDto
                {
                    Id = u.Id,
                    Nombre = u.Nombre,
                    Email = u.Email,
                    Tareas = u
                        .Tareas.Select(t => new TareaDto
                        {
                            Id = t.Id,
                            Titulo = t.Titulo,
                            Completada = t.Completada,
                        })
                        .ToList(),
                })
                .FirstOrDefaultAsync();

            return usuario == null ? NotFound() : Ok(usuario);
        }

        // Actualizar usuario
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, CrearUsuarioDto dto)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null)
                return NotFound();

            usuario.Nombre = dto.Nombre;
            usuario.Email = dto.Email;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // Eliminar usuario
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null)
                return NotFound();

            _context.Usuarios.Remove(usuario);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
