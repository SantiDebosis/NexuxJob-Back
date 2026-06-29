using Microsoft.EntityFrameworkCore;
using NexusJob.Models.User;
using NexusJob.Models.Role;
using NexusJob.Models.Empleo;
using NexusJob.Models.Muro;

namespace NexusJob.Config
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Vacante> Vacantes { get; set; }
        public DbSet<PreguntaTecnica> PreguntasTecnicas { get; set; }
        public DbSet<Postulacion> Postulaciones { get; set; }
        public DbSet<Publicacion> Publicaciones { get; set; }
        public DbSet<Comentario> Comentarios { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().HasIndex(x => x.UserName).IsUnique();
            modelBuilder.Entity<User>().HasIndex(x => x.Email).IsUnique();
            modelBuilder.Entity<Role>().HasIndex(x => x.Name).IsUnique();

            // Muchos a Muchos entre Usuarios y Roles
            modelBuilder.Entity<User>()
                .HasMany(x => x.Roles)
                .WithMany()
                .UsingEntity<UserRoles>(
                    l => l.HasOne<Role>().WithMany().HasForeignKey(x => x.RoleId),
                    r => r.HasOne<User>().WithMany().HasForeignKey(x => x.UserId)
                );

            // Relación Vacante -> Preguntas (Borrado en cascada permitido)
            modelBuilder.Entity<Vacante>()
                .HasMany(b => b.Preguntas)
                .WithOne()
                .HasForeignKey(c => c.VacanteId)
                .OnDelete(DeleteBehavior.Cascade);

            // Relación Postulación -> Candidato (Restringido para evitar ciclos)
            modelBuilder.Entity<Postulacion>()
                .HasOne(p => p.Candidato)
                .WithMany()
                .HasForeignKey(p => p.CandidatoId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Postulacion>()
                .HasOne(p => p.Vacante)
                .WithMany()
                .HasForeignKey(p => p.VacanteId)
                .OnDelete(DeleteBehavior.Cascade);

            // Relación Publicación -> Comentarios (Borrado en cascada permitido)
            modelBuilder.Entity<Publicacion>()
                .HasMany(p => p.Comentarios)
                .WithOne()
                .HasForeignKey(c => c.PublicacionId)
                .OnDelete(DeleteBehavior.Cascade);

            // CORRECCIÓN DEL ERROR: Romper el ciclo de cascada múltiple en los comentarios del usuario
            modelBuilder.Entity<Comentario>()
                .HasOne(c => c.Autor)
                .WithMany()
                .HasForeignKey(c => c.AutorId)
                .OnDelete(DeleteBehavior.Restrict); // <-- Evita que SQL Server falle por caminos múltiples
        }
    }
}