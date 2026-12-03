namespace Lab5.Contracts;

/// <summary>
/// Describes an object that exposes its fuel consumption.
/// </summary>
public interface IFuelConsumable
{
    /// <summary>
    /// Gets the amount of fuel consumed per 100 kilometres.
    /// </summary>
    double FuelConsumptionLitersPer100Km { get; }
}
