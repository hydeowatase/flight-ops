using FlightOps.Application.DTOs;

namespace FlightOps.Application.Services;

public interface IAirportService
{
    Task<IReadOnlyList<AirportResponse>> GetAllAsync(CancellationToken ct = default);
    Task<AirportResponse?> GetByIdAsync(Guid id, CancellationToken ct = default);
}
