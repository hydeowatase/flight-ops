using FlightOps.Domain.Entities;

namespace FlightOps.Domain.Services;

/// <summary>
/// Service for computing flight metrics: distance, flight time, and fuel consumption.
/// All calculations are pure domain logic with no dependencies on infrastructure.
/// </summary>
public static class FlightCalculationService
{
    // Earth radius in kilometers - used for Haversine formula
    private const double EarthRadiusKm = 6371.0;

    // Conversion factor from nautical miles (knots) to kilometers per hour
    // 1 knot = 1.852 km/h (this is the standard aviation conversion)
    private const double KnotsToKmPerHour = 1.852;

    /// <summary>
    /// Calculates great-circle distance between two geographic points using the Haversine formula.
    /// </summary>
    /// <remarks>
    /// The Haversine formula provides accuracy of more or less 0.5% for typical flight distances.
    /// Haversine is more accurate than Euclidean distance because it accounts for Earth's curvature.
    /// For precision requirements of air traffic management, would need ellipsoidal model (WGS84),
    /// but for this application Haversine is sufficient.
    /// </remarks>
    /// <param name="lat1">Departure latitude in decimal degrees</param>
    /// <param name="lon1">Departure longitude in decimal degrees</param>
    /// <param name="lat2">Destination latitude in decimal degrees</param>
    /// <param name="lon2">Destination longitude in decimal degrees</param>
    /// <returns>Distance in kilometers</returns>
    public static double ComputeDistanceKm(double lat1, double lon1, double lat2, double lon2)
    {
        // Convert all coordinates to radians for trigonometric calculations
        var lat1Rad = ToRadians(lat1);
        var lat2Rad = ToRadians(lat2);
        var dLat = ToRadians(lat2 - lat1);
        var dLon = ToRadians(lon2 - lon1);

        // Haversine formula: a = sin²(dLat/2) + cos(lat1)*cos(lat2)*sin²(dLon/2)
        // This calculates the intermediate value 'a' used in the great-circle distance formula
        var coeficiente = Math.Sin(dLat / 2) * Math.Sin(dLat / 2)
                        + Math.Cos(lat1Rad) * Math.Cos(lat2Rad)
                        * Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

        // c = 2 * atan2(√a, √(1−a)) - the central angle in radians
        var c = 2 * Math.Atan2(Math.Sqrt(coeficiente), Math.Sqrt(1 - coeficiente));

        // Multiply the central angle by Earth's radius to get the distance
        return EarthRadiusKm * c;
    }

    /// <summary>
    /// Calculates the flight time in hours based on distance and aircraft cruise speed.
    /// </summary>
    /// <remarks>
    /// This calculation assumes constant cruise speed throughout the entire flight.
    /// In reality, aircrafts have climbing and descent phases with different speeds,
    /// but for our model is not necessary include this complexity. The result should be
    /// consider as average estimate, not precise value.
    /// </remarks>
    public static double ComputeFlightTimeHours(double distanceKm, double cruiseSpeedKnots)
    {
        // Validate inputs to prevent invalid calculations
        if (cruiseSpeedKnots <= 0)
            throw new ArgumentException("Cruise speed must be positive.", nameof(cruiseSpeedKnots));
        if (distanceKm < 0)
            throw new ArgumentException("Distance cannot be negative.", nameof(distanceKm));

        // Convert cruise speed from knots to km/h for consistency with distance measurement
        var cruiseKmPerHour = cruiseSpeedKnots * KnotsToKmPerHour;

        // Simple calculation: time = distance / speed
        // Note: assumes aircraft maintains constant speed (no wind, no altitude changes)
        return distanceKm / cruiseKmPerHour;
    }

    /// <summary>
    /// Computes all flight metrics (distance, time, fuel) for a given route and aircraft.
    /// This is the primary method used by the application to calculate flight data.
    /// </summary>
    /// <remarks>
    /// Fuel calculation = takeoff burn + cruise burn
    /// Takeoff burn is a fixed consumption during takeoff phase (typically 10-15 minutes).
    /// Cruise burn is the rate per hour times the total cruise duration.
    ///
    /// WARNING: This does NOT include descent, landing, or taxi fuel.
    /// In a more realistic model, would add more or less 5-10% extra for these phases.
    /// </remarks>
    public static (double distanceKm, double flightTimeHours, double totalFuelKg) ComputeFlightMetrics(
        Airport departure,
        Airport destination,
        Aircraft aircraft)
    {
        // Defensive programming: fail fast if null references passed
        ArgumentNullException.ThrowIfNull(departure);
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(aircraft);

        // Calculate the great-circle distance between airports
        var distanceKm = ComputeDistanceKm(
            departure.Latitude, departure.Longitude,
            destination.Latitude, destination.Longitude);

        // Calculate how long the flight takes at cruise speed
        var flightTimeHours = ComputeFlightTimeHours(distanceKm, aircraft.CruiseSpeedKnots);

        // Calculo do combustvel: queimado na decolagem + queimado durante o cruzeiro
        var totalFuelKg = aircraft.TakeoffFuelEffortKg
                        + (aircraft.FuelBurnRateKgPerHour * flightTimeHours);

        return (distanceKm, flightTimeHours, totalFuelKg);
    }

    /// <summary>
    /// Converts degrees to radians. Standard trigonometric conversion required for
    /// the Haversine formula calculations.
    /// </summary>
    private static double ToRadians(double degrees) => degrees * Math.PI / 180.0;
}