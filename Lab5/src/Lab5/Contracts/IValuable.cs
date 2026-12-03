namespace Lab5.Contracts;

/// <summary>
/// Describes an object that has a monetary value.
/// </summary>
public interface IValuable
{
    /// <summary>
    /// Gets the current market value of the object.
    /// </summary>
    decimal MarketValue { get; }
}
