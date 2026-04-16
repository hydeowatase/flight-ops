using FlightOps.Application.DTOs;

namespace FlightOps.Application.Services;

public interface IAircraftService
{
    Task<IReadOnlyList<AircraftResponse>> GetAllAsync(CancellationToken ct = default);
    Task<AircraftResponse?> GetByIdAsync(Guid id, CancellationToken ct = default);
}
