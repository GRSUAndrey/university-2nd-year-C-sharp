using System.Text.Json;
using Lab5.Builders;
using Lab5.Domain;

namespace Lab5.Configuration;

/// <summary>
/// Loads a taxi park and its heterogeneous cars from a JSON configuration file.
/// </summary>
public static class TaxiParkJsonLoader
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public static TaxiPark LoadFromFile(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ArgumentException("File path cannot be empty.", nameof(filePath));
        }

        string json = File.ReadAllText(filePath);
        return LoadFromJson(json);
    }

    public static TaxiPark LoadFromJson(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            throw new ArgumentException("JSON configuration cannot be empty.", nameof(json));
        }

        TaxiParkConfiguration configuration =
            JsonSerializer.Deserialize<TaxiParkConfiguration>(json, SerializerOptions)
            ?? throw new JsonException("The taxi park configuration is empty.");

        if (configuration.Vehicles is null)
        {
            throw new JsonException("The 'Vehicles' collection cannot be null.");
        }

        var builder = new TaxiParkBuilder(configuration.Name);

        foreach (VehicleConfiguration vehicle in configuration.Vehicles)
        {
            builder.AddCar(CreatePassengerCar(vehicle));
        }

        return builder.Build();
    }

    private static PassengerCar CreatePassengerCar(VehicleConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);

        if (string.IsNullOrWhiteSpace(configuration.Type))
        {
            throw new InvalidDataException("Every vehicle must have a non-empty type.");
        }

        return configuration.Type.Trim().ToLowerInvariant() switch
        {
            "sedan" => new Sedan(
                configuration.Id,
                configuration.Brand,
                configuration.Model,
                configuration.ManufactureYear,
                configuration.MaxSpeedKmh,
                configuration.FuelConsumptionLitersPer100Km,
                configuration.MarketValue,
                configuration.PassengerCapacity,
                configuration.DoorCount,
                configuration.HasComfortPackage),

            "hatchback" => new Hatchback(
                configuration.Id,
                configuration.Brand,
                configuration.Model,
                configuration.ManufactureYear,
                configuration.MaxSpeedKmh,
                configuration.FuelConsumptionLitersPer100Km,
                configuration.MarketValue,
                configuration.PassengerCapacity,
                configuration.DoorCount,
                configuration.RearSeatsFoldable),

            "suv" => new Suv(
                configuration.Id,
                configuration.Brand,
                configuration.Model,
                configuration.ManufactureYear,
                configuration.MaxSpeedKmh,
                configuration.FuelConsumptionLitersPer100Km,
                configuration.MarketValue,
                configuration.PassengerCapacity,
                configuration.DoorCount,
                configuration.HasAllWheelDrive),

            _ => throw new InvalidDataException(
                $"Unsupported vehicle type '{configuration.Type}'. Supported types: Sedan, Hatchback, SUV.")
        };
    }
}
