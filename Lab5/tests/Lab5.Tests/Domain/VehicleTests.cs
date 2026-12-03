using Lab5.Contracts;
using Lab5.Domain;
using Lab5.Tests.Support;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lab5.Tests.Domain;

[TestClass]
public sealed class VehicleTests
{
    [TestMethod]
    public void Sedan_ExposesItsSpecificVehicleTypeAndProperties()
    {
        Sedan sedan = CarFactory.CreateSedan();

        Assert.AreEqual("Sedan", sedan.VehicleType);
        Assert.IsTrue(sedan.HasComfortPackage);
        Assert.AreEqual(4, sedan.PassengerCapacity);
    }

    [TestMethod]
    public void Hatchback_ExposesItsSpecificVehicleTypeAndProperties()
    {
        Hatchback hatchback = CarFactory.CreateHatchback();

        Assert.AreEqual("Hatchback", hatchback.VehicleType);
        Assert.IsTrue(hatchback.RearSeatsFoldable);
        Assert.AreEqual(5, hatchback.DoorCount);
    }

    [TestMethod]
    public void Suv_ExposesItsSpecificVehicleTypeAndProperties()
    {
        Suv suv = CarFactory.CreateSuv();

        Assert.AreEqual("SUV", suv.VehicleType);
        Assert.IsTrue(suv.HasAllWheelDrive);
    }

    [TestMethod]
    public void Vehicle_ImplementsUserDefinedFuelAndValueInterfaces()
    {
        Vehicle vehicle = CarFactory.CreateSedan(fuel: 7.4, value: 21_500m);
        IFuelConsumable fuelConsumable = vehicle;
        IValuable valuable = vehicle;

        Assert.AreEqual(7.4, fuelConsumable.FuelConsumptionLitersPer100Km, 0.0001);
        Assert.AreEqual(21_500m, valuable.MarketValue);
    }

    [TestMethod]
    public void CompareTo_OrdersVehiclesByFuelConsumption()
    {
        Vehicle lowConsumption = CarFactory.CreateHatchback(fuel: 6.0);
        Vehicle highConsumption = CarFactory.CreateSuv(fuel: 8.0);

        Assert.IsTrue(lowConsumption.CompareTo(highConsumption) < 0);
    }

    [TestMethod]
    public void Equals_UsesVehicleIdentifierIgnoringCase()
    {
        Vehicle first = CarFactory.CreateSedan("TAXI-1");
        Vehicle second = CarFactory.CreateSuv("taxi-1");

        Assert.IsTrue(first.Equals(second));
        Assert.AreEqual(first.GetHashCode(), second.GetHashCode());
    }

    [TestMethod]
    public void Constructor_RejectsNonPositiveMaximumSpeed()
    {
        Assert.ThrowsException<ArgumentOutOfRangeException>(() =>
            new Sedan(
                "BAD-1", "Toyota", "Camry", 2021, 0, 7.0,
                20_000m, 4, 4, false));
    }

    [TestMethod]
    public void Constructor_RejectsNegativeFuelConsumption()
    {
        Assert.ThrowsException<ArgumentOutOfRangeException>(() =>
            new Sedan(
                "BAD-2", "Toyota", "Camry", 2021, 200, -1.0,
                20_000m, 4, 4, false));
    }

    [TestMethod]
    public void Constructor_RejectsNegativeMarketValue()
    {
        Assert.ThrowsException<ArgumentOutOfRangeException>(() =>
            new Sedan(
                "BAD-3", "Toyota", "Camry", 2021, 200, 7.0,
                -1m, 4, 4, false));
    }

    [TestMethod]
    public void PassengerCar_RejectsZeroPassengerCapacity()
    {
        Assert.ThrowsException<ArgumentOutOfRangeException>(() =>
            new Sedan(
                "BAD-4", "Toyota", "Camry", 2021, 200, 7.0,
                20_000m, 0, 4, false));
    }
}
