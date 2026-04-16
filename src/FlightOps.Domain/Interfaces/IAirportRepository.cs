using FlightOps.Domain.Entities;

namespace FlightOps.Domain.Interfaces;

public interface IAirportRepository
{
    Task<Airport?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<Airport>> GetAllAsync(CancellationToken ct = default);
}