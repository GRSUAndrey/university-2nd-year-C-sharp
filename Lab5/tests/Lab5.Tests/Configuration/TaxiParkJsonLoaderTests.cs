using System.Text.Json;
using Lab5.Configuration;
using Lab5.Domain;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lab5.Tests.Configuration;

[TestClass]
public sealed class TaxiParkJsonLoaderTests
{
    [TestMethod]
    public void LoadFromJson_CreatesHeterogeneousTaxiPark()
    {
        const string json = """
        {
          "Name": "JSON Fleet",
          "Vehicles": [
            {
              "Type": "Sedan", "Id": "S-1", "Brand": "Toyota", "Model": "Camry",
              "ManufactureYear": 2021, "MaxSpeedKmh": 210,
              "FuelConsumptionLitersPer100Km": 7.1, "MarketValue": 23000,
              "PassengerCapacity": 4, "DoorCount": 4, "HasComfortPackage": true
            },
            {
              "Type": "Hatchback", "Id": "H-1", "Brand": "Kia", "Model": "Rio",
              "ManufactureYear": 2020, "MaxSpeedKmh": 185,
              "FuelConsumptionLitersPer100Km": 6.2, "MarketValue": 12000,
              "PassengerCapacity": 4, "DoorCount": 5, "RearSeatsFoldable": true
            },
            {
              "Type": "SUV", "Id": "U-1", "Brand": "Toyota", "Model": "RAV4",
              "ManufactureYear": 2022, "MaxSpeedKmh": 200,
              "FuelConsumptionLitersPer100Km": 8.1, "MarketValue": 28500,
              "PassengerCapacity": 5, "DoorCount": 5, "HasAllWheelDrive": true
            }
          ]
        }
        """;

        TaxiPark taxiPark = TaxiParkJsonLoader.LoadFromJson(json);

        Assert.AreEqual("JSON Fleet", taxiPark.Name);
        Assert.AreEqual(3, taxiPark.Count);
        Assert.IsInstanceOfType(taxiPark.Cars[0], typeof(Sedan));
        Assert.IsInstanceOfType(taxiPark.Cars[1], typeof(Hatchback));
        Assert.IsInstanceOfType(taxiPark.Cars[2], typeof(Suv));
        Assert.AreEqual(63_500m, taxiPark.TotalFleetValue);
    }

    [TestMethod]
    public void LoadFromJson_ThrowsForUnsupportedVehicleType()
    {
        const string json = """
        {
          "Name": "Invalid Fleet",
          "Vehicles": [ { "Type": "Truck", "Id": "T-1" } ]
        }
        """;

        Assert.ThrowsException<InvalidDataException>(
            () => TaxiParkJsonLoader.LoadFromJson(json));
    }

    [TestMethod]
    public void LoadFromJson_ThrowsForEmptyJson()
    {
        Assert.ThrowsException<ArgumentException>(
            () => TaxiParkJsonLoader.LoadFromJson(" "));
    }

    [TestMethod]
    public void LoadFromJson_ThrowsForMalformedJson()
    {
        Assert.ThrowsException<JsonException>(
            () => TaxiParkJsonLoader.LoadFromJson("{not-json}"));
    }
}
