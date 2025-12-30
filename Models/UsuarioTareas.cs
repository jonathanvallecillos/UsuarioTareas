using System.ComponentModel.DataAnnotations;

namespace UsuarioTareasAPI.Models
{
    public class UsuarioTareas
    {
        public int Id { get; set; }

        [Required]
        public string Titulo { get; set; } = string.Empty;

        public bool Completada { get; set; } = false;

        // Clave foránea
        public int UsuarioId { get; set; }
        public Usuario Usuario { get; set; } = null!;
    }
}
