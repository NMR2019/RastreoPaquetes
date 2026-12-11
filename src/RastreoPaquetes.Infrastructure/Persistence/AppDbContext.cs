using Microsoft.EntityFrameworkCore;
using RastreoPaquetes.Domain.Entities;

namespace RastreoPaquetes.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        
    }

    public DbSet<Paquete> Paquetes => Set<Paquete>();
    public DbSet<EmpresaEnvio> EmpresasEnvio => Set<EmpresaEnvio>();
    public DbSet<TransitoPaquete> TransitosPaquete => Set<TransitoPaquete>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<EmpresaEnvio>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Nombre).IsRequired().HasMaxLength(150);
            entity.Property(e => e.Codigo).IsRequired().HasMaxLength(50);
            entity.HasIndex(e => e.Codigo).IsUnique();
        });

        modelBuilder.Entity<Paquete>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.Property(p => p.NumeroSeguimiento).IsRequired().HasMaxLength(100);
            entity.Property(p => p.EstadoActual).IsRequired();
            entity.Property(p => p.FechaCreacion).IsRequired();
            entity.HasIndex(p => new { p.EmpresaEnvioId, p.NumeroSeguimiento}).IsUnique();
            entity.HasOne(p => p.EmpresaEnvio).WithMany(e => e.Paquetes).HasForeignKey(p => p.EmpresaEnvioId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<TransitoPaquete>(entity =>
        {
           entity.HasKey(t => t.Id);
           entity.Property(t => t.Estado).IsRequired();
           entity.Property(t => t.Ubicacion).HasMaxLength(200);
           entity.Property(t => t.Descripcion).HasMaxLength(500);
           entity.Property(t => t.FechaEvento).IsRequired();
           entity.HasIndex(t => new {t.PaqueteId, t.FechaEvento});
           entity.HasOne(t => t.Paquete).WithMany(p => p.HistorialTransitos).HasForeignKey(t => t.PaqueteId).OnDelete(DeleteBehavior.Cascade);

        });  
    }
}