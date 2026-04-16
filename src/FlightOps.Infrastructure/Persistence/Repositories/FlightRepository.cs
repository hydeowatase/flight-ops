using System.Linq.Expressions;
using FlightOps.Domain.Entities;
using FlightOps.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FlightOps.Infrastructure.Persistence.Repositories;

public sealed class FlightRepository : IFlightRepository
{
    private readonly FlightOpsDbContext _db;

    public FlightRepository(FlightOpsDbContext db)
    {
        _db = db;
    }

    public Task<Flight?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        _db.Flights.FirstOrDefaultAsync(f => f.Id == id, ct);

    public async Task<IReadOnlyList<Flight>> GetAllAsync(CancellationToken ct = default) =>
        await _db.Flights.AsNoTracking().ToListAsync(ct);

    public async Task AddAsync(Flight flight, CancellationToken ct = default)
    {
        _db.Flights.Add(flight);
        await _db.SaveChangesAsync(ct);
    }

    public Task UpdateAsync(Flight flight, CancellationToken ct = default) =>
        _db.SaveChangesAsync(ct);

    public async Task DeleteAsync(Flight flight, CancellationToken ct = default)
    {
        _db.Flights.Remove(flight);
        await _db.SaveChangesAsync(ct);
    }

    public async Task<(IReadOnlyList<Flight> Items, int TotalCount)> GetPagedAsync(
        int page, int pageSize, string? sortBy, bool ascending, CancellationToken ct = default)
    {
        var query = _db.Flights.AsNoTracking();

        query = ApplySort(query, sortBy, ascending);

        // TODO: add database indexes on ScheduledDate, DistanceKm, FlightTimeHours for large datasets
        var total = await query.CountAsync(ct);
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return (items, total);
    }

    private static IQueryable<Flight> ApplySort(IQueryable<Flight> query, string? sortBy, bool ascending)
    {
        Expression<Func<Flight, object>> keySelector = sortBy?.ToLowerInvariant() switch
        {
            "distancekm" => f => f.DistanceKm,
            "flighttimehours" => f => f.FlightTimeHours,
            "totalfuelkg" => f => f.TotalFuelKg,
            _ => f => f.ScheduledDate
        };

        return ascending ? query.OrderBy(keySelector) : query.OrderByDescending(keySelector);
    }
}
