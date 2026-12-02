using Microsoft.EntityFrameworkCore;
using VetTurnosApp.Models;

namespace VetTurnosApp.Data
{
    public class VetContext : DbContext
    {
        public VetContext(DbContextOptions<VetContext> options) : base(options)
        {
        }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Mascota> Mascotas { get; set; }
        public DbSet<Especialista> Especialistas { get; set; }
        public DbSet<Turno> Turnos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Usuario>().HasData(
                new Usuario { Id = 1, NombreCompleto = "Administrador Veterinaria", Email = "admin@gmail.com", Password = "admin123", Rol = "Admin" }
            );

            modelBuilder.Entity<Especialista>().HasData(
                new Especialista { Id = 1, NombreCompleto = "Dra. Laura Gómez", Especialidad = "Dermatología", Telefono = "11-4589-2210", ImagenUrl = "/images/dermatologia.jpg" },
                new Especialista { Id = 2, NombreCompleto = "Dr. Martín Pereyra", Especialidad = "Traumatología", Telefono = "11-6321-8894", ImagenUrl = "/images/traumatologia.jpg" },
                new Especialista { Id = 3, NombreCompleto = "Dra. Sofía Méndez", Especialidad = "Gastroenterología", Telefono = "11-5092-3341", ImagenUrl = "/images/gastroenterologia.jpg" },
                new Especialista { Id = 4, NombreCompleto = "Dr. Carlos Ruiz", Especialidad = "Clínica General", Telefono = "11-3948-7712", ImagenUrl = "/images/clinica.jpg" }
            );
        }
    }
}