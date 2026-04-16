namespace FlightOps.Application.DTOs;

public sealed record AircraftResponse(
    Guid Id,
    string Registration,
    string Model,
    double CruiseSpeedKnots,
    double FuelBurnRateKgPerHour,
    double TakeoffFuelEffortKg);
