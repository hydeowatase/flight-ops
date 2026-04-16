using FlightOps.Application.DTOs;
using FlightOps.Application.Mappers;
using FlightOps.Domain.Interfaces;

namespace FlightOps.Application.Services;

public sealed class AirportService : IAirportService
{
    private readonly IAirportRepository _airports;

    public AirportService(IAirportRepository airports)
    {
        _airports = airports;
    }

    public async Task<IReadOnlyList<AirportResponse>> GetAllAsync(CancellationToken ct = default)
    {
        var airports = await _airports.GetAllAsync(ct);
        return airports.Select(AirportMapper.ToResponse).ToList();
    }

    public async Task<AirportResponse?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var airport = await _airports.GetByIdAsync(id, ct);
        return airport is null ? null : AirportMapper.ToResponse(airport);
    }
}
