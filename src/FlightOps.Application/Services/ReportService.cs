using FlightOps.Application.DTOs;
using FlightOps.Application.Mappers;
using FlightOps.Domain.Interfaces;

namespace FlightOps.Application.Services;

public sealed class ReportService : IReportService
{
    private readonly IFlightRepository _flights;

    public ReportService(IFlightRepository flights)
    {
        _flights = flights;
    }

    public async Task<ReportSummaryResponse> GetSummaryAsync(CancellationToken ct = default)
    {
        var flights = await _flights.GetAllAsync(ct);
        var mapped = flights.Select(FlightMapper.ToResponse).ToList();
        var totalDistance = flights.Sum(f => f.DistanceKm);
        var totalFuel = flights.Sum(f => f.TotalFuelKg);
        return new ReportSummaryResponse(flights.Count, totalDistance, totalFuel, mapped, DateTime.UtcNow);
    }
}
