using FlightOps.Application.DTOs;
using FlightOps.Domain.Entities;

namespace FlightOps.Application.Mappers;

public static class AircraftMapper
{
    public static AircraftResponse ToResponse(Aircraft aircraft) =>
        new(
            aircraft.Id,
            aircraft.Registration,
            aircraft.Model,
            aircraft.CruiseSpeedKnots,
            aircraft.FuelBurnRateKgPerHour,
            aircraft.TakeoffFuelEffortKg);
}
