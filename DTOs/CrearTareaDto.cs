using System.ComponentModel.DataAnnotations;

namespace UsuarioTareasAPI.DTOs
{
    public class CrearTareaDto
    {
        [Required]
        public string Titulo { get; set; } = string.Empty;

        public bool Completada { get; set; } = false;
    }
}
