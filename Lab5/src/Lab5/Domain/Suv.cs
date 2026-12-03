namespace Lab5.Domain;

/// <summary>
/// Represents a sport utility vehicle (SUV) used as a taxi.
/// </summary>
public sealed class Suv : PassengerCar
{
    public Suv(
        string id,
        string brand,
        string model,
        int manufactureYear,
        int maxSpeedKmh,
        double fuelConsumptionLitersPer100Km,
        decimal marketValue,
        int passengerCapacity,
        int doorCount,
        bool hasAllWheelDrive)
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
        HasAllWheelDrive = hasAllWheelDrive;
    }

    public bool HasAllWheelDrive { get; }

    public override string VehicleType => "SUV";
}
