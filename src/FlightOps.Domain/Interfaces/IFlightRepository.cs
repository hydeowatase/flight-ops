using FlightOps.Domain.Entities;

namespace FlightOps.Domain.Interfaces;

public interface IFlightRepository
{
    Task<Flight?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<Flight>> GetAllAsync(CancellationToken ct = default);
    Task AddAsync(Flight flight, CancellationToken ct = default);
    Task UpdateAsync(Flight flight, CancellationToken ct = default);
    Task DeleteAsync(Flight flight, CancellationToken ct = default);
    Task<(IReadOnlyList<Flight> Items, int TotalCount)> GetPagedAsync(int page, int pageSize, string? sortBy, bool ascending, CancellationToken ct = default);
}