using FlightOps.Domain.Entities;
using FlightOps.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FlightOps.Infrastructure.Persistence.Repositories;

public sealed class AircraftRepository : IAircraftRepository
{
    private readonly FlightOpsDbContext _db;

    public AircraftRepository(FlightOpsDbContext db)
    {
        _db = db;
    }

    public Task<Aircraft?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        _db.Aircrafts.FirstOrDefaultAsync(a => a.Id == id, ct);

    public async Task<IReadOnlyList<Aircraft>> GetAllAsync(CancellationToken ct = default) =>
        await _db.Aircrafts.AsNoTracking().ToListAsync(ct);
}
