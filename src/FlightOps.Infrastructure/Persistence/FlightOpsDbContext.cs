using FlightOps.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FlightOps.Infrastructure.Persistence;

public sealed class FlightOpsDbContext : DbContext
{
    public FlightOpsDbContext(DbContextOptions<FlightOpsDbContext> options) : base(options) { }

    public DbSet<Airport> Airports => Set<Airport>();
    public DbSet<Aircraft> Aircrafts => Set<Aircraft>();
    public DbSet<Flight> Flights => Set<Flight>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(FlightOpsDbContext).Assembly);
    }
}
