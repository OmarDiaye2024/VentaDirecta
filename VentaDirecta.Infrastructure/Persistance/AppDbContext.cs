using Microsoft.EntityFrameworkCore;
using VentaDirecta.Domain.Entities;

namespace VentaDirecta.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public DbSet<Seller> Sellers => Set<Seller>();

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
