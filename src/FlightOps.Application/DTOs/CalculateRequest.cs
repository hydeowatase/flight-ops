namespace FlightOps.Application.DTOs;

public sealed record CalculateRequest(
    Guid DepartureAirportId,
    Guid DestinationAirportId,
    Guid AircraftId);
