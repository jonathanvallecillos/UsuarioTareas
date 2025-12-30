using System.ComponentModel.DataAnnotations;

namespace UsuarioTareasAPI.Models
{
    public class Usuario
    {
        public int Id { get; set; }

        [Required]
        public string Nombre { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        // Relación: un usuario tiene muchas tareas
        public List<UsuarioTareas> Tareas { get; set; } = new();
    }
}
