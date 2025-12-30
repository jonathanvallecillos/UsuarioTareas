namespace UsuarioTareasAPI.DTOs
{
    public class UsuarioDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public List<TareaDto> Tareas { get; set; } = new();
    }
}
