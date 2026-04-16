using FlightOps.Application.Interfaces;
using FlightOps.Domain.Interfaces;
using FlightOps.Infrastructure.Persistence;
using FlightOps.Infrastructure.Persistence.Repositories;
using FlightOps.Infrastructure.Stubs;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FlightOps.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<FlightOpsDbContext>(options =>
            options.UseNpgsql(connectionString));

        services.AddScoped<IAirportRepository, AirportRepository>();
        services.AddScoped<IAircraftRepository, AircraftRepository>();
        services.AddScoped<IFlightRepository, FlightRepository>();

        services.AddScoped<IFlightApprovalWorkflow, NoOpFlightApprovalWorkflow>();

        return services;
    }
}
