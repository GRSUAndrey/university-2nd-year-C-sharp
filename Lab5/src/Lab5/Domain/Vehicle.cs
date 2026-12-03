using Lab5.Contracts;

namespace Lab5.Domain;

/// <summary>
/// Represents the common characteristics of a vehicle in the taxi park.
/// </summary>
public abstract class Vehicle : IFuelConsumable, IValuable,
    IComparable<Vehicle>, IEquatable<Vehicle>
{
    protected Vehicle(
        string id,
        string brand,
        string model,
        int manufactureYear,
        int maxSpeedKmh,
        double fuelConsumptionLitersPer100Km,
        decimal marketValue)
    {
        Id = ValidateRequiredText(id, nameof(id));
        Brand = ValidateRequiredText(brand, nameof(brand));
        Model = ValidateRequiredText(model, nameof(model));

        if (manufactureYear < 1886)
        {
            throw new ArgumentOutOfRangeException(
                nameof(manufactureYear), "The manufacture year must be 1886 or later.");
        }

        if (maxSpeedKmh <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(maxSpeedKmh), "Maximum speed must be greater than zero.");
        }

        if (!double.IsFinite(fuelConsumptionLitersPer100Km) ||
            fuelConsumptionLitersPer100Km < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(fuelConsumptionLitersPer100Km),
                "Fuel consumption must be a finite, non-negative number.");
        }

        if (marketValue < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(marketValue), "Market value cannot be negative.");
        }

        ManufactureYear = manufactureYear;
        MaxSpeedKmh = maxSpeedKmh;
        FuelConsumptionLitersPer100Km = fuelConsumptionLitersPer100Km;
        MarketValue = marketValue;
    }

    public string Id { get; }

    public string Brand { get; }

    public string Model { get; }

    public int ManufactureYear { get; }

    public int MaxSpeedKmh { get; }

    public double FuelConsumptionLitersPer100Km { get; }

    public decimal MarketValue { get; }

    /// <summary>
    /// Gets the specific vehicle type. Implemented by each concrete vehicle class.
    /// </summary>
    public abstract string VehicleType { get; }

    /// <summary>
    /// Compares vehicles by fuel consumption, then by brand, model and identifier.
    /// This provides a stable natural ordering for the fleet.
    /// </summary>
    public int CompareTo(Vehicle? other)
    {
        if (other is null)
        {
            return 1;
        }

        int result = FuelConsumptionLitersPer100Km.CompareTo(
            other.FuelConsumptionLitersPer100Km);

        if (result != 0)
        {
            return result;
        }

        result = StringComparer.OrdinalIgnoreCase.Compare(Brand, other.Brand);
        if (result != 0)
        {
            return result;
        }

        result = StringComparer.OrdinalIgnoreCase.Compare(Model, other.Model);
        return result != 0
            ? result
            : StringComparer.OrdinalIgnoreCase.Compare(Id, other.Id);
    }

    /// <summary>
    /// Vehicles are considered equal when they have the same unique identifier.
    /// </summary>
    public bool Equals(Vehicle? other)
    {
        return other is not null &&
               StringComparer.OrdinalIgnoreCase.Equals(Id, other.Id);
    }

    public override bool Equals(object? obj)
    {
        return obj is Vehicle other && Equals(other);
    }

    public override int GetHashCode()
    {
        return StringComparer.OrdinalIgnoreCase.GetHashCode(Id);
    }

    public override string ToString()
    {
        return $"{Brand} {Model} ({VehicleType}, {ManufactureYear})";
    }

    private static string ValidateRequiredText(string value, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("The value cannot be empty.", parameterName);
        }

        return value.Trim();
    }
}
