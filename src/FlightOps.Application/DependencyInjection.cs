using FlightOps.Application.Services;
using FlightOps.Application.Validators;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace FlightOps.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAirportService, AirportService>();
        services.AddScoped<IAircraftService, AircraftService>();
        services.AddScoped<IFlightService, FlightService>();
        services.AddScoped<IReportService, ReportService>();

        services.AddValidatorsFromAssemblyContaining<CreateFlightRequestValidator>();

        return services;
    }
}
