using AT_DOTNET.Models;
using Microsoft.EntityFrameworkCore;

namespace AT_DOTNET.Data;

public class DatabaseContext(DbContextOptions<DatabaseContext> options) : DbContext(options)
{
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Destino> Destinos => Set<Destino>();
    public DbSet<PacoteTuristico> PacotesTuristicos => Set<PacoteTuristico>();
    public DbSet<Reserva> Reservas => Set<Reserva>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PacoteTuristico>()
            .HasMany(p => p.Destinos)
            .WithMany(d => d.Pacotes)
            .UsingEntity(j => j.ToTable("PacoteDestinos"));
        
        modelBuilder.Entity<PacoteTuristico>()
            .Property(p => p.Preco)
            .HasColumnType("decimal(18,2)");
        
        modelBuilder.Entity<PacoteTuristico>()
            .HasQueryFilter(p => !p.IsDeleted);

        modelBuilder.Entity<Reserva>()
            .HasOne(r => r.Cliente)
            .WithMany(c => c.Reservas)
            .HasForeignKey(r => r.ClienteId)
            .OnDelete(DeleteBehavior.Restrict);
        
        modelBuilder.Entity<Reserva>()
            .HasOne(r => r.PacoteTuristico)
            .WithMany(p => p.Reservas)
            .HasForeignKey(r => r.PacoteTuristicoId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}