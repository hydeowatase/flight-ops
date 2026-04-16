namespace FlightOps.Application.DTOs;

public sealed record AirportResponse(
    Guid Id,
    string Icao,
    string Iata,
    string Name,
    double Latitude,
    double Longitude,
    string Country);
