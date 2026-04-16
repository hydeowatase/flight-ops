namespace FlightOps.Domain.Entities;

public sealed class Aircraft
{
    public Guid Id { get; private set; }
    public string Registration { get; private set; } = null!;
    public string Model { get; private set; } = null!;
    public double CruiseSpeedKnots { get; private set; }
    public double FuelBurnRateKgPerHour { get; private set; }
    public double TakeoffFuelEffortKg { get; private set; }

    private Aircraft() { }

    public Aircraft(
        Guid id,
        string registration,
        string model,
        double cruiseSpeedKnots,
        double fuelBurnRateKgPerHour,
        double takeoffFuelEffortKg)
    {
        if (string.IsNullOrWhiteSpace(registration))
            throw new ArgumentException("Registration is required.", nameof(registration));
        if (string.IsNullOrWhiteSpace(model))
            throw new ArgumentException("Model is required.", nameof(model));
        if (cruiseSpeedKnots <= 0)
            throw new ArgumentOutOfRangeException(nameof(cruiseSpeedKnots), "Cruise speed must be positive.");
        if (fuelBurnRateKgPerHour < 0)
            throw new ArgumentOutOfRangeException(nameof(fuelBurnRateKgPerHour), "Fuel burn rate cannot be negative.");
        if (takeoffFuelEffortKg < 0)
            throw new ArgumentOutOfRangeException(nameof(takeoffFuelEffortKg), "Takeoff fuel effort cannot be negative.");

        Id = id;
        Registration = registration;
        Model = model;
        CruiseSpeedKnots = cruiseSpeedKnots;
        FuelBurnRateKgPerHour = fuelBurnRateKgPerHour;
        TakeoffFuelEffortKg = takeoffFuelEffortKg;
    }
}