namespace Lab5.Configuration;

/// <summary>
/// Represents the JSON configuration of a taxi park.
/// </summary>
public sealed class TaxiParkConfiguration
{
    public string Name { get; init; } = string.Empty;

    public List<VehicleConfiguration> Vehicles { get; init; } = [];
}

/// <summary>
/// Represents the configuration of one passenger car.
/// Type-specific properties are used by the matching concrete car class.
/// </summary>
public sealed class VehicleConfiguration
{
    public string Type { get; init; } = string.Empty;

    public string Id { get; init; } = string.Empty;

    public string Brand { get; init; } = string.Empty;

    public string Model { get; init; } = string.Empty;

    public int ManufactureYear { get; init; }

    public int MaxSpeedKmh { get; init; }

    public double FuelConsumptionLitersPer100Km { get; init; }

    public decimal MarketValue { get; init; }

    public int PassengerCapacity { get; init; }

    public int DoorCount { get; init; } = 4;

    public bool HasComfortPackage { get; init; }

    public bool RearSeatsFoldable { get; init; }

    public bool HasAllWheelDrive { get; init; }
}
