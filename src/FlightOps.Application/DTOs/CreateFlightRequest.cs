namespace FlightOps.Application.DTOs;

public sealed record CreateFlightRequest(
    Guid DepartureAirportId,
    Guid DestinationAirportId,
    Guid AircraftId,
    DateOnly ScheduledDate);
