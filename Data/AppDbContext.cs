using Microsoft.EntityFrameworkCore;
using VeterinariaAPI.Models;

namespace VeterinariaAPI.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Propietario> Propietarios => Set<Propietario>();

    public DbSet<Mascota> Mascotas => Set<Mascota>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configuración de la entidad Propietario
        modelBuilder.Entity<Propietario>(entity =>
        {
            entity.HasKey(p => p.Id);

            entity.Property(p => p.Nombre)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(p => p.Telefono)
                .IsRequired()
                .HasMaxLength(20);

            entity.Property(p => p.Correo)
                .HasMaxLength(150);
        });

        // Configuración de la entidad Mascota
        modelBuilder.Entity<Mascota>(entity =>
        {
            entity.HasKey(m => m.Id);

            entity.Property(m => m.Nombre)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(m => m.Especie)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(m => m.Raza)
                .HasMaxLength(50);

            // Relación Uno a Muchos
            entity.HasOne(m => m.Propietario)
                .WithMany(p => p.Mascotas)
                .HasForeignKey(m => m.PropietarioId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}