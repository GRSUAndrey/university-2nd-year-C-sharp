namespace Lab5.Domain;

/// <summary>
/// Represents a sedan passenger car.
/// </summary>
public sealed class Sedan : PassengerCar
{
    public Sedan(
        string id,
        string brand,
        string model,
        int manufactureYear,
        int maxSpeedKmh,
        double fuelConsumptionLitersPer100Km,
        decimal marketValue,
        int passengerCapacity,
        int doorCount,
        bool hasComfortPackage)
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
        HasComfortPackage = hasComfortPackage;
    }

    public bool HasComfortPackage { get; }

    public override string VehicleType => "Sedan";
}
