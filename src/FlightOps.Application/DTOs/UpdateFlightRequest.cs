namespace FlightOps.Application.DTOs;

public sealed record UpdateFlightRequest(
    Guid DepartureAirportId,
    Guid DestinationAirportId,
    Guid AircraftId,
    DateOnly ScheduledDate);
