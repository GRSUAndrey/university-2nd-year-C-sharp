namespace Lab5.Domain;

/// <summary>
/// Represents a hatchback passenger car.
/// </summary>
public sealed class Hatchback : PassengerCar
{
    public Hatchback(
        string id,
        string brand,
        string model,
        int manufactureYear,
        int maxSpeedKmh,
        double fuelConsumptionLitersPer100Km,
        decimal marketValue,
        int passengerCapacity,
        int doorCount,
        bool rearSeatsFoldable)
        : base(
            id,
            brand,
            model,
            manufactureYear,
            maxSpeedKmh,
            fuelConsumptionLitersPer100Km,
            marketValue,
            passengerCapacity,
            doorCount)
    {
        RearSeatsFoldable = rearSeatsFoldable;
    }

    public bool RearSeatsFoldable { get; }

    public override string VehicleType => "Hatchback";
}
