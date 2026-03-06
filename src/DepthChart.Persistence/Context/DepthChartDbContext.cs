using DepthChart.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace DepthChart.Persistence.Context;

public class DepthChartDbContext : DbContext
{
    public DbSet<Team> Teams { get; set; }
    public DbSet<DepthChartEntry> DepthChartEntries { get; set; }
    public DbSet<Player> Players { get; set; }

    public DepthChartDbContext(DbContextOptions<DepthChartDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Team>()
            .HasMany(t => t.DepthChartEntries)
            .WithOne()
            .HasForeignKey(e => e.TeamId);

        modelBuilder.Entity<DepthChartEntry>()
            .OwnsOne(e => e.Player);
    }
}
