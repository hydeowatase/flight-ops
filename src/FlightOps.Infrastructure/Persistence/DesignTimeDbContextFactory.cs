using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace FlightOps.Infrastructure.Persistence;

public sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<FlightOpsDbContext>
{
    public FlightOpsDbContext CreateDbContext(string[] args)
    {
        const string connectionString =
            "Host=localhost;Port=5432;Database=flightops;Username=flightops_user;Password=change-me-in-real-env";

        var options = new DbContextOptionsBuilder<FlightOpsDbContext>()
            .UseNpgsql(connectionString)
            .Options;

        return new FlightOpsDbContext(options);
    }
}
