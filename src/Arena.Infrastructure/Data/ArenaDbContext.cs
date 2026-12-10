using Arena.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Arena.Infrastructure.Data;

public class ArenaDbContext : DbContext
{
    public ArenaDbContext(DbContextOptions<ArenaDbContext> options)
        : base(options)
    {
    }

    public DbSet<Quadra> Quadras => Set<Quadra>();

    public DbSet<Reserva> Reservas => Set<Reserva>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ArenaDbContext).Assembly);
    }
}
