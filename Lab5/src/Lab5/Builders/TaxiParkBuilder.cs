using Lab5.Domain;

namespace Lab5.Builders;

/// <summary>
/// Builds a taxi park from a set of heterogeneous passenger cars.
/// </summary>
public sealed class TaxiParkBuilder
{
    private readonly List<PassengerCar> _cars = [];

    public TaxiParkBuilder(string name)
    {
        Name = name;
    }

    public string Name { get; }

    public TaxiParkBuilder AddCar(PassengerCar car)
    {
        ArgumentNullException.ThrowIfNull(car);
        _cars.Add(car);
        return this;
    }

    public TaxiParkBuilder AddCars(IEnumerable<PassengerCar> cars)
    {
        ArgumentNullException.ThrowIfNull(cars);

        foreach (PassengerCar car in cars)
        {
            AddCar(car);
        }

        return this;
    }

    public TaxiPark Build()
    {
        return new TaxiPark(Name, _cars);
    }
}
