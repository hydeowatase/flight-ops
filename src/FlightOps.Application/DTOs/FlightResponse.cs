namespace FlightOps.Application.DTOs;

public sealed record FlightResponse(
    Guid Id,
    Guid DepartureAirportId,
    Guid DestinationAirportId,
    Guid AircraftId,
    DateOnly ScheduledDate,
    double DistanceKm,
    double FlightTimeHours,
    double TotalFuelKg);
