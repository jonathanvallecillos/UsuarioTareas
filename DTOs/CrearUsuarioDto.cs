using System.ComponentModel.DataAnnotations;

namespace UsuarioTareasAPI.DTOs
{
    public class CrearUsuarioDto
    {
        [Required]
        public string Nombre { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;
    }
}
