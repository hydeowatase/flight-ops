using FlightOps.Domain.Entities;
using FlightOps.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace FlightOps.Infrastructure.Persistence.Seed;

public static class DataSeeder
{
    public static async Task SeedAsync(FlightOpsDbContext db, CancellationToken ct = default)
    {
        if (await db.Airports.AnyAsync(ct))
            return;

        var airports = new[]
        {
            new Airport(Guid.NewGuid(), new IcaoCode("EGLL"), new IataCode("LHR"), "London Heathrow", 51.4700, -0.4543, "United Kingdom"),
            new Airport(Guid.NewGuid(), new IcaoCode("EGKK"), new IataCode("LGW"), "London Gatwick", 51.1537, -0.1821, "United Kingdom"),
            new Airport(Guid.NewGuid(), new IcaoCode("LFPG"), new IataCode("CDG"), "Paris Charles de Gaulle", 49.0097, 2.5479, "France"),
            new Airport(Guid.NewGuid(), new IcaoCode("EDDF"), new IataCode("FRA"), "Frankfurt am Main", 50.0379, 8.5622, "Germany"),
            new Airport(Guid.NewGuid(), new IcaoCode("LPPT"), new IataCode("LIS"), "Lisbon Portela", 38.7813, -9.1357, "Portugal"),
            new Airport(Guid.NewGuid(), new IcaoCode("LEMD"), new IataCode("MAD"), "Madrid Barajas", 40.4719, -3.5626, "Spain"),
            new Airport(Guid.NewGuid(), new IcaoCode("KJFK"), new IataCode("JFK"), "John F. Kennedy International", 40.6413, -73.7781, "United States"),
            new Airport(Guid.NewGuid(), new IcaoCode("KLAX"), new IataCode("LAX"), "Los Angeles International", 33.9416, -118.4085, "United States"),
            new Airport(Guid.NewGuid(), new IcaoCode("OMDB"), new IataCode("DXB"), "Dubai International", 25.2532, 55.3657, "United Arab Emirates"),
            new Airport(Guid.NewGuid(), new IcaoCode("RJTT"), new IataCode("HND"), "Tokyo Haneda", 35.5494, 139.7798, "Japan"),
        };

        var aircraft = new[]
        {
            new Aircraft(Guid.NewGuid(), "G-EZBA", "Airbus A320-200", 447, 2500, 600),
            new Aircraft(Guid.NewGuid(), "G-DHLF", "Boeing 737-800", 453, 2700, 650),
            new Aircraft(Guid.NewGuid(), "G-STBA", "Boeing 777-300ER", 490, 7500, 1500),
        };

        await db.Airports.AddRangeAsync(airports, ct);
        await db.Aircrafts.AddRangeAsync(aircraft, ct);
        await db.SaveChangesAsync(ct);
    }
}
