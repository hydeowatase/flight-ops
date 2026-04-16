namespace FlightOps.Domain.Entities;

public sealed class Flight
{
    public Guid Id { get; private set; }
    public Guid DepartureAirportId { get; private set; }
    public Guid DestinationAirportId { get; private set; }
    public Guid AircraftId { get; private set; }
    public DateOnly ScheduledDate { get; private set; }
    public double DistanceKm { get; private set; }
    public double FlightTimeHours { get; private set; }
    public double TotalFuelKg { get; private set; }

    private Flight() { }

    public Flight(
        Guid id,
        Guid departureAirportId,
        Guid destinationAirportId,
        Guid aircraftId,
        DateOnly scheduledDate,
        double distanceKm,
        double flightTimeHours,
        double totalFuelKg)
    {
        Validate(departureAirportId, destinationAirportId, aircraftId, distanceKm, flightTimeHours, totalFuelKg);

        Id = id;
        DepartureAirportId = departureAirportId;
        DestinationAirportId = destinationAirportId;
        AircraftId = aircraftId;
        ScheduledDate = scheduledDate;
        DistanceKm = distanceKm;
        FlightTimeHours = flightTimeHours;
        TotalFuelKg = totalFuelKg;
    }

    public void UpdateItinerary(
        Guid departureAirportId,
        Guid destinationAirportId,
        Guid aircraftId,
        DateOnly scheduledDate,
        double distanceKm,
        double flightTimeHours,
        double totalFuelKg)
    {
        Validate(departureAirportId, destinationAirportId, aircraftId, distanceKm, flightTimeHours, totalFuelKg);

        DepartureAirportId = departureAirportId;
        DestinationAirportId = destinationAirportId;
        AircraftId = aircraftId;
        ScheduledDate = scheduledDate;
        DistanceKm = distanceKm;
        FlightTimeHours = flightTimeHours;
        TotalFuelKg = totalFuelKg;
    }

    private static void Validate(
        Guid departureAirportId,
        Guid destinationAirportId,
        Guid aircraftId,
        double distanceKm,
        double flightTimeHours,
        double totalFuelKg)
    {
        if (departureAirportId == Guid.Empty)
            throw new ArgumentException("Departure airport is required.", nameof(departureAirportId));
        if (destinationAirportId == Guid.Empty)
            throw new ArgumentException("Destination airport is required.", nameof(destinationAirportId));
        if (aircraftId == Guid.Empty)
            throw new ArgumentException("Aircraft is required.", nameof(aircraftId));
        if (distanceKm < 0)
            throw new ArgumentOutOfRangeException(nameof(distanceKm), "Distance cannot be negative.");
        if (flightTimeHours < 0)
            throw new ArgumentOutOfRangeException(nameof(flightTimeHours), "Flight time cannot be negative.");
        if (totalFuelKg < 0)
            throw new ArgumentOutOfRangeException(nameof(totalFuelKg), "Total fuel cannot be negative.");
    }
}