using FlightOps.Application.DTOs;
using FlightOps.Application.Mappers;
using FlightOps.Domain.Interfaces;

namespace FlightOps.Application.Services;

public sealed class AircraftService : IAircraftService
{
    private readonly IAircraftRepository _aircraft;

    public AircraftService(IAircraftRepository aircraft)
    {
        _aircraft = aircraft;
    }

    public async Task<IReadOnlyList<AircraftResponse>> GetAllAsync(CancellationToken ct = default)
    {
        var items = await _aircraft.GetAllAsync(ct);
        return items.Select(AircraftMapper.ToResponse).ToList();
    }

    public async Task<AircraftResponse?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var aircraft = await _aircraft.GetByIdAsync(id, ct);
        return aircraft is null ? null : AircraftMapper.ToResponse(aircraft);
    }
}
