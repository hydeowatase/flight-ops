namespace FlightOps.Application.DTOs;

public sealed record CalculateResponse(
    double DistanceKm,
    double FlightTimeHours,
    double TotalFuelKg);
