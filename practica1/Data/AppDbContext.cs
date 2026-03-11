using practica1.Models;
using Microsoft.EntityFrameworkCore;
namespace practica1.Data
{
    public class AppDbContext : DbContext
    {
        // Constructor requerido por EF Core para la inyección de dependencias
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // AQUÍ IRÍAN TUS TABLAS
        public DbSet<Users> Users { get; set; }
        // Ejemplo: public DbSet<Role> Roles { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Aquí iría la configuración Fluent API para tus tablas
            // (Nombres de tablas, llaves primarias, relaciones, índices, etc.)
        }
    }
}
