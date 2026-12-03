namespace Lab5.Domain;

/// <summary>
/// Represents a passenger vehicle that can be included in a taxi fleet.
/// </summary>
public abstract class PassengerCar : Vehicle
{
    protected PassengerCar(
        string id,
        string brand,
        string model,
        int manufactureYear,
        int maxSpeedKmh,
        double fuelConsumptionLitersPer100Km,
        decimal marketValue,
        int passengerCapacity,
        int doorCount)
        : base(
            id,
            brand,
            model,
            manufactureYear,
            maxSpeedKmh,
            fuelConsumptionLitersPer100Km,
            marketValue)
    {
        if (passengerCapacity <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(passengerCapacity), "Passenger capacity must be greater than zero.");
        }

        if (doorCount is < 2 or > 5)
        {
            throw new ArgumentOutOfRangeException(
                nameof(doorCount), "A passenger car must have between 2 and 5 doors.");
        }

        PassengerCapacity = passengerCapacity;
        DoorCount = doorCount;
    }

    public int PassengerCapacity { get; }

    public int DoorCount { get; }
}
