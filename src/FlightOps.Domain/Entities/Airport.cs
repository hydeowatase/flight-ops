using FlightOps.Domain.ValueObjects;

namespace FlightOps.Domain.Entities;

public sealed class Airport
{
    public Guid Id { get; private set; }
    public IcaoCode Icao { get; private set; } = null!;
    public IataCode Iata { get; private set; } = null!;
    public string Name { get; private set; } = null!;
    public double Latitude { get; private set; }
    public double Longitude { get; private set; }
    public string Country { get; private set; } = null!;

    private Airport() { }

    public Airport(
        Guid id,
        IcaoCode icao,
        IataCode iata,
        string name,
        double latitude,
        double longitude,
        string country)
    {
        ArgumentNullException.ThrowIfNull(icao);
        ArgumentNullException.ThrowIfNull(iata);
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name is required.", nameof(name));
        if (string.IsNullOrWhiteSpace(country))
            throw new ArgumentException("Country is required.", nameof(country));
        if (latitude is < -90 or > 90)
            throw new ArgumentOutOfRangeException(nameof(latitude), "Latitude must be within [-90, 90].");
        if (longitude is < -180 or > 180)
            throw new ArgumentOutOfRangeException(nameof(longitude), "Longitude must be within [-180, 180].");

        Id = id;
        Icao = icao;
        Iata = iata;
        Name = name;
        Latitude = latitude;
        Longitude = longitude;
        Country = country;
    }
}