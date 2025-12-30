using Microsoft.EntityFrameworkCore;
using UsuarioTareasAPI.Models;

namespace UsuarioTareasAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<Usuario> Usuarios => Set<Usuario>();
        public DbSet<UsuarioTareas> Tareas => Set<UsuarioTareas>();
    }
}
