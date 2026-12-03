using Lab5.Builders;
using Lab5.Domain;
using Lab5.Tests.Support;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lab5.Tests.Builders;

[TestClass]
public sealed class TaxiParkBuilderTests
{
    [TestMethod]
    public void Build_CreatesFleetFromDifferentPassengerCarTypes()
    {
        TaxiPark taxiPark = new TaxiParkBuilder("Mixed Fleet")
            .AddCar(CarFactory.CreateSedan("SED-1"))
            .AddCar(CarFactory.CreateHatchback("HAT-1"))
            .AddCar(CarFactory.CreateSuv("SUV-1"))
            .Build();

        Assert.AreEqual(3, taxiPark.Count);
        Assert.IsInstanceOfType(taxiPark.Cars[0], typeof(Sedan));
        Assert.IsInstanceOfType(taxiPark.Cars[1], typeof(Hatchback));
        Assert.IsInstanceOfType(taxiPark.Cars[2], typeof(Suv));
    }

    [TestMethod]
    public void AddCars_AddsAllCarsFromCollection()
    {
        PassengerCar[] cars =
        [
            CarFactory.CreateSedan("SED-1"),
            CarFactory.CreateHatchback("HAT-1")
        ];

        TaxiPark taxiPark = new TaxiParkBuilder("Batch Fleet")
            .AddCars(cars)
            .Build();

        Assert.AreEqual(2, taxiPark.Count);
    }

    [TestMethod]
    public void Build_CopiesBuilderState()
    {
        var builder = new TaxiParkBuilder("Copy Check")
            .AddCar(CarFactory.CreateSedan("SED-1"));

        TaxiPark firstBuild = builder.Build();
        builder.AddCar(CarFactory.CreateSuv("SUV-1"));

        Assert.AreEqual(1, firstBuild.Count);
        Assert.AreEqual(2, builder.Build().Count);
    }

    [TestMethod]
    public void AddCar_RejectsNull()
    {
        var builder = new TaxiParkBuilder("Null Check");

        Assert.ThrowsException<ArgumentNullException>(() => builder.AddCar(null!));
    }
}
