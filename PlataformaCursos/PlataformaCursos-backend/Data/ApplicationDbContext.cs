using Microsoft.EntityFrameworkCore;
using PlataformaCursos_backend.Models;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace PlataformaCursos_backend.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // DbSet para cada entidad (tabla)
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }
        public DbSet<PasswordRecovery> PasswordRecoveries { get; set; }

        // Método llamado durante la creación del modelo
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuración de relaciones y restricciones

            // 1. Relación uno a muchos: Rol -> Usuarios
            modelBuilder.Entity<User>()
                .HasOne(u => u.Role)
                .WithMany(r => r.Users)
                .HasForeignKey(u => u.IdRol)
                .OnDelete(DeleteBehavior.Restrict); // Evita eliminar un rol si hay usuarios asociados

            // 2. Relación uno a muchos: Instructor -> Cursos
            modelBuilder.Entity<Course>()
                .HasOne(c => c.Instructor)
                .WithMany(u => u.CoursesCreated)
                .HasForeignKey(c => c.IdInstructor)
                .OnDelete(DeleteBehavior.Restrict);

            // 3. Relación muchos a muchos entre Usuario y Curso a través de Enrollment
            modelBuilder.Entity<Enrollment>()
                .HasKey(e => e.IdInscripcion); // PK

            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.User)
                .WithMany(u => u.Enrollments)
                .HasForeignKey(e => e.IdUsuario)
                .OnDelete(DeleteBehavior.Cascade); // Si se borra un usuario, se borran sus inscripciones

            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.Course)
                .WithMany(c => c.Enrollments)
                .HasForeignKey(e => e.IdCurso)
                .OnDelete(DeleteBehavior.Restrict); // No permitir borrar un curso si tiene inscripciones

            // 4. Relación uno a muchos: Usuario -> Solicitudes de recuperación
            modelBuilder.Entity<PasswordRecovery>()
                .HasOne(p => p.User)
                .WithMany(u => u.PasswordRecoveries)
                .HasForeignKey(p => p.IdUsuario)
                .OnDelete(DeleteBehavior.Cascade);

            // Configuraciones adicionales (longitudes, índices, etc.)
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasIndex(u => u.Email).IsUnique(); // Email único
                entity.Property(u => u.Nombre).HasMaxLength(100).IsRequired();
                entity.Property(u => u.Email).HasMaxLength(100).IsRequired();
                entity.Property(u => u.Password).IsRequired();
                entity.Property(u => u.FechaRegistro).HasDefaultValueSql("GETUTCDATE()");
            });

            modelBuilder.Entity<Role>(entity =>
            {
                entity.HasIndex(r => r.Nombre).IsUnique();
                entity.Property(r => r.Nombre).HasMaxLength(50).IsRequired();
            });

            modelBuilder.Entity<Course>(entity =>
            {
                entity.Property(c => c.Titulo).HasMaxLength(200).IsRequired();
                entity.Property(c => c.FechaCreacion).HasDefaultValueSql("GETUTCDATE()");
            });

            modelBuilder.Entity<Enrollment>(entity =>
            {
                entity.Property(e => e.FechaInscripcion).HasDefaultValueSql("GETUTCDATE()");
            });

            modelBuilder.Entity<PasswordRecovery>(entity =>
            {
                entity.Property(p => p.Token).IsRequired();
                entity.HasIndex(p => p.Token).IsUnique(); // Tokens únicos
            });

            // ----- Datos semilla (Seed Data) -----
            // Roles iniciales
            modelBuilder.Entity<Role>().HasData(
                new Role { IdRol = 1, Nombre = "administrador", Descripcion = "Acceso total al sistema" },
                new Role { IdRol = 2, Nombre = "instructor", Descripcion = "Puede crear y administrar cursos" },
                new Role { IdRol = 3, Nombre = "estudiante", Descripcion = "Puede visualizar e inscribirse a cursos" }
            );

            // (Opcional) Usuario administrador por defecto (la contraseña debe ser un hash)
            // Para esto es mejor crear una migración después de tener el servicio de hash.
            // Normalmente no se seedean usuarios en OnModelCreating, sino en migraciones separadas.
        }
    }
}