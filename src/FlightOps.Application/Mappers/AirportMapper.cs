using FlightOps.Application.DTOs;
using FlightOps.Domain.Entities;

namespace FlightOps.Application.Mappers;

public static class AirportMapper
{
    public static AirportResponse ToResponse(Airport airport) =>
        new(
            airport.Id,
            airport.Icao.Value,
            airport.Iata.Value,
            airport.Name,
            airport.Latitude,
            airport.Longitude,
            airport.Country);
}
