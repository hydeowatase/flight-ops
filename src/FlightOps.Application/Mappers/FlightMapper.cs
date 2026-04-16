using FlightOps.Application.DTOs;
using FlightOps.Domain.Entities;

namespace FlightOps.Application.Mappers;

public static class FlightMapper
{
    public static FlightResponse ToResponse(Flight flight) =>
        new(
            flight.Id,
            flight.DepartureAirportId,
            flight.DestinationAirportId,
            flight.AircraftId,
            flight.ScheduledDate,
            flight.DistanceKm,
            flight.FlightTimeHours,
            flight.TotalFuelKg);

    public static Flight ToDomain(
        CreateFlightRequest request,
        double distanceKm,
        double flightTimeHours,
        double totalFuelKg) =>
        new(
            Guid.NewGuid(),
            request.DepartureAirportId,
            request.DestinationAirportId,
            request.AircraftId,
            request.ScheduledDate,
            distanceKm,
            flightTimeHours,
            totalFuelKg);
}
