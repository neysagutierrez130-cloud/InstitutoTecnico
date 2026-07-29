using Microsoft.EntityFrameworkCore;
using InstitutoTecnico.Models;

namespace InstitutoTecnico.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
        public DbSet<Usuario> Usuarios => Set<Usuario>();
        public DbSet<Estudiante> Estudiantes => Set<Estudiante>();
        public DbSet<Carrera> Carreras => Set<Carrera>();
        public DbSet<Materia> Materias => Set<Materia>();
        public DbSet<Pago> Pagos => Set<Pago>();
        public DbSet<Noticia> Noticias => Set<Noticia>();
        public DbSet<Contacto> Contactos => Set<Contacto>();
        public DbSet<Configuracion> Configuraciones => Set<Configuracion>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Usuario>().HasIndex(u => u.Username).IsUnique();
            modelBuilder.Entity<Usuario>().HasIndex(u => u.Correo).IsUnique();
            modelBuilder.Entity<Estudiante>().HasIndex(e => e.CI).IsUnique();
            modelBuilder.Entity<Carrera>().HasIndex(c => c.Nombre).IsUnique();
            modelBuilder.Entity<Pago>().HasIndex(p => p.Codigo).IsUnique();
            modelBuilder.Entity<Materia>().HasIndex(m => new { m.CarreraId, m.Codigo }).IsUnique();

            modelBuilder.Entity<Estudiante>()
                .HasOne(e => e.Usuario).WithMany().HasForeignKey(e => e.UsuarioId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Estudiante>()
                .HasOne(e => e.Carrera).WithMany(c => c.Estudiantes).HasForeignKey(e => e.CarreraId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Materia>()
                .HasOne(m => m.Carrera).WithMany(c => c.Materias).HasForeignKey(m => m.CarreraId).OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Pago>()
                .HasOne(p => p.Estudiante).WithMany().HasForeignKey(p => p.EstudianteId).OnDelete(DeleteBehavior.Cascade);
        }
    }
}
