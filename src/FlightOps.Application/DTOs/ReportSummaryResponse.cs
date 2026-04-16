namespace FlightOps.Application.DTOs;

public sealed record ReportSummaryResponse(
    int TotalFlights,
    double TotalDistanceKm,
    double TotalFuelKg,
    IReadOnlyList<FlightResponse> Flights,
    DateTime GeneratedAt);
