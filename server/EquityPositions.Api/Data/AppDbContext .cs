using EquityPositions.Models;
using Microsoft.EntityFrameworkCore;

namespace EquityPositions.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Trade> Trades { get; set; }
    public DbSet<Position> Positions { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Trade>()
            .HasKey(t => t.TransactionId);

        modelBuilder.Entity<Position>()
            .HasKey(p => p.positionId);
    }
}
