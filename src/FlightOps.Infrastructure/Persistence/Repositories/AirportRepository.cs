using FlightOps.Domain.Entities;
using FlightOps.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FlightOps.Infrastructure.Persistence.Repositories;

public sealed class AirportRepository : IAirportRepository
{
    private readonly FlightOpsDbContext _db;

    public AirportRepository(FlightOpsDbContext db)
    {
        _db = db;
    }

    public Task<Airport?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        _db.Airports.FirstOrDefaultAsync(a => a.Id == id, ct);

    public async Task<IReadOnlyList<Airport>> GetAllAsync(CancellationToken ct = default) =>
        await _db.Airports.AsNoTracking().ToListAsync(ct);
}
