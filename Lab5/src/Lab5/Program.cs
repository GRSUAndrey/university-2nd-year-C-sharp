using Lab5.Configuration;

string configurationPath = Path.Combine(
    AppContext.BaseDirectory,
    "Data",
    "taxi-park.json");

try
{
    var taxiPark = TaxiParkJsonLoader.LoadFromFile(configurationPath);

    Console.WriteLine($"Taxi park: {taxiPark.Name}");
    Console.WriteLine($"Vehicles in fleet: {taxiPark.Count}");
    Console.WriteLine($"Total fleet value: {taxiPark.TotalFleetValue:N2}");

    Console.WriteLine();
    Console.WriteLine("Vehicles sorted by fuel consumption:");
    foreach (var car in taxiPark.GetCarsSortedByFuelConsumption())
    {
        Console.WriteLine(
            $"{car.Id}: {car} - {car.FuelConsumptionLitersPer100Km:F1} L/100 km");
    }

    Console.WriteLine();
    Console.WriteLine("Vehicles with a maximum speed from 190 to 200 km/h:");
    foreach (var car in taxiPark.FindCarsBySpeedRange(190, 200))
    {
        Console.WriteLine($"{car.Id}: {car} - {car.MaxSpeedKmh} km/h");
    }
}
catch (Exception exception)
{
    Console.Error.WriteLine($"Application error: {exception.Message}");
    Environment.ExitCode = 1;
}
