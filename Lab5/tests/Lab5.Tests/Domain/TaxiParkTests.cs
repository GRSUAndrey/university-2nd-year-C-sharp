using Lab5.Domain;
using Lab5.Tests.Support;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lab5.Tests.Domain;

[TestClass]
public sealed class TaxiParkTests
{
    [TestMethod]
    public void TotalFleetValue_ReturnsSumOfAllCarValues()
    {
        var taxiPark = new TaxiPark(
            "Central Taxi",
            [
                CarFactory.CreateSedan("A-1", value: 20_000m),
                CarFactory.CreateHatchback("B-1", value: 12_000m),
                CarFactory.CreateSuv("C-1", value: 25_000m)
            ]);

        Assert.AreEqual(57_000m, taxiPark.TotalFleetValue);
    }

    [TestMethod]
    public void GetCarsSortedByFuelConsumption_ReturnsAscendingOrder()
    {
        var taxiPark = new TaxiPark(
            "Central Taxi",
            [
                CarFactory.CreateSedan("A-1", fuel: 7.0),
                CarFactory.CreateHatchback("B-1", fuel: 6.0),
                CarFactory.CreateSuv("C-1", fuel: 8.0)
            ]);

        string[] actualIds = taxiPark.GetCarsSortedByFuelConsumption()
            .Select(car => car.Id)
            .ToArray();

        CollectionAssert.AreEqual(new[] { "B-1", "A-1", "C-1" }, actualIds);
    }

    [TestMethod]
    public void FindCarsBySpeedRange_IncludesBothRangeBoundaries()
    {
        var taxiPark = new TaxiPark(
            "Central Taxi",
            [
                CarFactory.CreateSedan("LOW", speed: 189),
                CarFactory.CreateHatchback("MIN", speed: 190),
                CarFactory.CreateSuv("MAX", speed: 200),
                CarFactory.CreateSedan("HIGH", speed: 201)
            ]);

        string[] actualIds = taxiPark.FindCarsBySpeedRange(190, 200)
            .Select(car => car.Id)
            .ToArray();

        CollectionAssert.AreEqual(new[] { "MIN", "MAX" }, actualIds);
    }

    [TestMethod]
    public void FindCarsBySpeedRange_ReturnsEmptyCollectionWhenNoCarMatches()
    {
        var taxiPark = new TaxiPark(
            "Central Taxi",
            [CarFactory.CreateSedan(speed: 180)]);

        Assert.AreEqual(0, taxiPark.FindCarsBySpeedRange(200, 220).Count);
    }

    [TestMethod]
    public void FindCarsBySpeedRange_ThrowsWhenMinimumIsNegative()
    {
        var taxiPark = new TaxiPark("Central Taxi", [CarFactory.CreateSedan()]);

        Assert.ThrowsException<ArgumentOutOfRangeException>(
            () => taxiPark.FindCarsBySpeedRange(-1, 200));
    }

    [TestMethod]
    public void FindCarsBySpeedRange_ThrowsWhenMaximumIsBelowMinimum()
    {
        var taxiPark = new TaxiPark("Central Taxi", [CarFactory.CreateSedan()]);

        Assert.ThrowsException<ArgumentOutOfRangeException>(
            () => taxiPark.FindCarsBySpeedRange(201, 200));
    }

    [TestMethod]
    public void Constructor_RejectsDuplicateIdentifiersIgnoringCase()
    {
        var cars = new PassengerCar[]
        {
            CarFactory.CreateSedan("CAR-1"),
            CarFactory.CreateHatchback("car-1")
        };

        Assert.ThrowsException<ArgumentException>(
            () => new TaxiPark("Central Taxi", cars));
    }

    [TestMethod]
    public void AddCar_RejectsDuplicateIdentifier()
    {
        var taxiPark = new TaxiPark("Central Taxi", [CarFactory.CreateSedan("CAR-1")]);

        Assert.ThrowsException<InvalidOperationException>(
            () => taxiPark.AddCar(CarFactory.CreateSuv("car-1")));
    }

    [TestMethod]
    public void RemoveCar_RemovesMatchingIdentifierIgnoringCase()
    {
        var taxiPark = new TaxiPark("Central Taxi", [CarFactory.CreateSedan("CAR-1")]);

        bool wasRemoved = taxiPark.RemoveCar("car-1");

        Assert.IsTrue(wasRemoved);
        Assert.AreEqual(0, taxiPark.Count);
    }

    [TestMethod]
    public void RemoveCar_ReturnsFalseWhenIdentifierDoesNotExist()
    {
        var taxiPark = new TaxiPark("Central Taxi", [CarFactory.CreateSedan()]);

        Assert.IsFalse(taxiPark.RemoveCar("UNKNOWN"));
    }

    [TestMethod]
    public void TaxiPark_CanBeEnumeratedThroughIEnumerable()
    {
        var taxiPark = new TaxiPark(
            "Central Taxi",
            [CarFactory.CreateSedan("A-1"), CarFactory.CreateSuv("B-1")]);

        string[] actualIds = taxiPark.Select(car => car.Id).ToArray();

        CollectionAssert.AreEqual(new[] { "A-1", "B-1" }, actualIds);
    }
}
