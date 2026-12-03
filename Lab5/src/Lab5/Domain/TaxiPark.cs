using System.Collections;

namespace Lab5.Domain;

/// <summary>
/// Represents a taxi company fleet containing different passenger car types.
/// </summary>
public sealed class TaxiPark : IEnumerable<PassengerCar>
{
    private readonly List<PassengerCar> _cars;

    public TaxiPark(string name, IEnumerable<PassengerCar> cars)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Taxi park name cannot be empty.", nameof(name));
        }

        ArgumentNullException.ThrowIfNull(cars);

        _cars = cars.ToList();
        if (_cars.Any(car => car is null))
        {
            throw new ArgumentException("A taxi park cannot contain null vehicles.", nameof(cars));
        }

        string? duplicateId = _cars
            .GroupBy(car => car.Id, StringComparer.OrdinalIgnoreCase)
            .FirstOrDefault(group => group.Count() > 1)?.Key;

        if (duplicateId is not null)
        {
            throw new ArgumentException(
                $"A vehicle with identifier '{duplicateId}' already exists.", nameof(cars));
        }

        Name = name.Trim();
    }

    public string Name { get; }

    public int Count => _cars.Count;

    /// <summary>
    /// Gets a read-only view of the cars currently in the fleet.
    /// </summary>
    public IReadOnlyList<PassengerCar> Cars => _cars.AsReadOnly();

    /// <summary>
    /// Calculates the total market value of all cars in the fleet.
    /// </summary>
    public decimal TotalFleetValue => _cars.Sum(car => car.MarketValue);

    /// <summary>
    /// Adds a car to the fleet. Vehicle identifiers must be unique.
    /// </summary>
    public void AddCar(PassengerCar car)
    {
        ArgumentNullException.ThrowIfNull(car);

        if (_cars.Any(existing => existing.Equals(car)))
        {
            throw new InvalidOperationException(
                $"A vehicle with identifier '{car.Id}' is already in the taxi park.");
        }

        _cars.Add(car);
    }

    /// <summary>
    /// Removes a car by its identifier. Returns false when no such car exists.
    /// </summary>
    public bool RemoveCar(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            throw new ArgumentException("Vehicle identifier cannot be empty.", nameof(id));
        }

        PassengerCar? car = _cars.FirstOrDefault(
            existing => StringComparer.OrdinalIgnoreCase.Equals(existing.Id, id.Trim()));

        return car is not null && _cars.Remove(car);
    }

    /// <summary>
    /// Returns a new read-only list ordered by fuel consumption in ascending order.
    /// Vehicle implements IComparable&lt;Vehicle&gt; to define this natural order.
    /// </summary>
    public IReadOnlyList<PassengerCar> GetCarsSortedByFuelConsumption()
    {
        return Array.AsReadOnly(_cars.OrderBy(car => (Vehicle)car).ToArray());
    }

    /// <summary>
    /// Finds all cars whose maximum speed is inside the inclusive speed range.
    /// </summary>
    public IReadOnlyList<PassengerCar> FindCarsBySpeedRange(
        int minimumSpeedKmh,
        int maximumSpeedKmh)
    {
        if (minimumSpeedKmh < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(minimumSpeedKmh), "Minimum speed cannot be negative.");
        }

        if (maximumSpeedKmh < minimumSpeedKmh)
        {
            throw new ArgumentOutOfRangeException(
                nameof(maximumSpeedKmh), "Maximum speed cannot be less than minimum speed.");
        }

        return Array.AsReadOnly(_cars
            .Where(car => car.MaxSpeedKmh >= minimumSpeedKmh &&
                          car.MaxSpeedKmh <= maximumSpeedKmh)
            .OrderBy(car => car.MaxSpeedKmh)
            .ThenBy(car => car.Brand, StringComparer.OrdinalIgnoreCase)
            .ThenBy(car => car.Model, StringComparer.OrdinalIgnoreCase)
            .ToArray());
    }

    public IEnumerator<PassengerCar> GetEnumerator()
    {
        return _cars.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}
