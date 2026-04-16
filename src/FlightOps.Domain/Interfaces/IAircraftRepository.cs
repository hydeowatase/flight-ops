using FlightOps.Domain.Entities;

namespace FlightOps.Domain.Interfaces;

public interface IAircraftRepository
{
    Task<Aircraft?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<Aircraft>> GetAllAsync(CancellationToken ct = default);
}