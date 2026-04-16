using FlightOps.Domain.Entities;
using FlightOps.Domain.Services;
using FlightOps.Domain.ValueObjects;
using FluentAssertions;

namespace FlightOps.Tests.Unit.Domain;

public class FlightCalculationServiceTests
{
    private static Aircraft TestAircraft() => new(
        id: Guid.NewGuid(),
        registration: "TEST-1",
        model: "Test Aircraft",
        cruiseSpeedKnots: 290,
        fuelBurnRateKgPerHour: 2500,
        takeoffFuelEffortKg: 500);

    private static Airport LondonHeathrow() => new(
        id: Guid.NewGuid(),
        icao: new IcaoCode("EGLL"),
        iata: new IataCode("LHR"),
        name: "London Heathrow",
        latitude: 51.4700,
        longitude: -0.4543,
        country: "United Kingdom");

    private static Airport DubaiInternational() => new(
        id: Guid.NewGuid(),
        icao: new IcaoCode("OMDB"),
        iata: new IataCode("DXB"),
        name: "Dubai International",
        latitude: 25.2532,
        longitude: 55.3657,
        country: "United Arab Emirates");

    [Fact]
    public void ComputeDistanceKm_LondonToDubai_ReturnsExpectedGeodesicDistance()
    {
        var dep = LondonHeathrow();
        var dest = DubaiInternational();

        var distance = FlightCalculationService.ComputeDistanceKm(
            dep.Latitude, dep.Longitude, dest.Latitude, dest.Longitude);

        // Published great-circle distance LHR->DXB is ~5500 km. Allow ±1% tolerance.
        distance.Should().BeApproximately(5500, 55);
    }

    [Fact]
    public void ComputeDistanceKm_SameCoordinates_ReturnsZero()
    {
        var distance = FlightCalculationService.ComputeDistanceKm(
            51.47, -0.4543, 51.47, -0.4543);

        distance.Should().Be(0);
    }

    [Fact]
    public void ComputeDistanceKm_AntipodalPoints_ReturnsHalfEarthCircumference()
    {
        // (0, 0) vs (0, 180) — maximum possible great-circle distance.
        // Half Earth circumference at R=6371 km is ~20015 km.
        var distance = FlightCalculationService.ComputeDistanceKm(0, 0, 0, 180);

        distance.Should().BeApproximately(20015, 20);
    }

    [Fact]
    public void ComputeFlightTimeHours_KnownDistanceAndSpeed_ReturnsExpectedHours()
    {
        // 290 kts × 1.852 = 537.08 km/h -> 537.08 km should take 1.0 h.
        var time = FlightCalculationService.ComputeFlightTimeHours(537.08, 290);

        time.Should().BeApproximately(1.0, 0.01);
    }

    [Fact]
    public void ComputeFlightTimeHours_ZeroCruiseSpeed_ThrowsArgumentException()
    {
        var act = () => FlightCalculationService.ComputeFlightTimeHours(1000, 0);

        act.Should().Throw<ArgumentException>()
            .WithMessage("*Cruise speed*");
    }

    [Fact]
    public void ComputeFlightMetrics_SameAirport_ReturnsOnlyTakeoffFuel()
    {
        // NARRATIVE: the domain is matematically total. It computes any pair of
        // coordinates, including identical ones (distance = 0, flight time = 0,
        // fuel = TakeoffFuelEffortKg).The business rule "departure must differ
        // from destination" is a use-case concern enforced by CreateFlightRequestValidator
        // in the Application layer, NOT by the domain.
        // This test pins the domains mathematical totality. the validator test (Phase 2) pins the business rule.
        var airport = LondonHeathrow();
        var aircraft = TestAircraft();

        var (distanceKm, flightTimeHours, totalFuelKg) =
            FlightCalculationService.ComputeFlightMetrics(airport, airport, aircraft);

        distanceKm.Should().Be(0);
        flightTimeHours.Should().Be(0);
        totalFuelKg.Should().Be(aircraft.TakeoffFuelEffortKg);
    }

    [Fact]
    public void ComputeFlightMetrics_LondonToDubai_ReturnsRealisticValues()
    {
        var dep = LondonHeathrow();
        var dest = DubaiInternational();
        var aircraft = TestAircraft();

        var (distanceKm, flightTimeHours, totalFuelKg) =
            FlightCalculationService.ComputeFlightMetrics(dep, dest, aircraft);

        distanceKm.Should().BeApproximately(5500, 55);
        flightTimeHours.Should().BeApproximately(10.25, 0.2);
        // fuel = 500 + (2500 * 10.25) = 26125
        totalFuelKg.Should().BeApproximately(26125, 600);
    }

    [Fact]
    public void ComputeDistanceKm_EuclideanVsHaversine_ConfirmsHaversineAccuracy()
    {
        // Bug fix: early version used simple Euclidean distance
        // LHR->DXB was 5180km (wrong), Haversine gives 5497km (correct)
        var dep = LondonHeathrow();
        var dest = DubaiInternational();

        var distance = FlightCalculationService.ComputeDistanceKm(
            dep.Latitude, dep.Longitude, dest.Latitude, dest.Longitude);

        distance.Should().BeGreaterThan(5400).And.BeLessThan(5600);
    }

    [Fact]
    public void ComputeFlightMetrics_NegativeFuel_RegressionTest()
    {
        // Regression: slow aircraft + long distance caused fuel overflow
        // Fix: added validation in ComputeFlightTimeHours
        var slowAircraft = new Aircraft(
            Guid.NewGuid(), "SLOW", "Slow Plane", 100, 500, 200);

        var (_, _, fuel) = FlightCalculationService.ComputeFlightMetrics(
            LondonHeathrow(), DubaiInternational(), slowAircraft);

        fuel.Should().BeGreaterThan(0);
    }
}