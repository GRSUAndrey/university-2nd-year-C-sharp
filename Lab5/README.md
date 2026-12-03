# Lab5 - Taxi Park

## Project overview

This project implements a taxi park as a complex object containing different types of passenger cars. It demonstrates class inheritance, abstract classes, polymorphism, user-defined interfaces, standard .NET interfaces, and the Builder design pattern.

The application loads the initial fleet from `src/Lab5/Data/taxi-park.json` and demonstrates the required operations:

1. Create a hierarchy of passenger cars.
2. Build a taxi park containing heterogeneous car objects.
3. Calculate the total market value of the fleet.
4. Sort the cars by fuel consumption in ascending order.
5. Find cars whose maximum speed belongs to a requested inclusive range.

All project names, identifiers, comments, documentation, sample data labels, and console messages are written in English.

## Requirements mapping

| Assignment requirement | Implementation |
|---|---|
| Classes, inheritance, and polymorphism | `Vehicle` -> `PassengerCar` -> `Sedan`, `Hatchback`, `Suv`; `VehicleType` is overridden by concrete classes. |
| Abstract classes | `Vehicle` and `PassengerCar`. |
| User-defined interfaces | `IFuelConsumable` and `IValuable`, implemented by `Vehicle`. |
| Standard .NET interfaces | `IComparable<Vehicle>`, `IEquatable<Vehicle>`, and `IEnumerable<PassengerCar>`. |
| Complex object construction | `TaxiParkBuilder` assembles a fleet from different `PassengerCar` implementations. |
| Fleet value | `TaxiPark.TotalFleetValue`. |
| Fuel-consumption sorting | `TaxiPark.GetCarsSortedByFuelConsumption()` uses the natural ordering defined by `Vehicle.CompareTo`. |
| Speed-range search | `TaxiPark.FindCarsBySpeedRange(minimumSpeedKmh, maximumSpeedKmh)`; both boundaries are inclusive. |
| Initialization data in a file | `TaxiParkJsonLoader` reads `Data/taxi-park.json`. |
| Unit tests | MSTest project `tests/Lab5.Tests`. |

## Project structure

```text
Lab5/
├── src/
│   └── Lab5/
│       ├── Builders/
│       │   └── TaxiParkBuilder.cs
│       ├── Configuration/
│       │   ├── TaxiParkConfiguration.cs
│       │   └── TaxiParkJsonLoader.cs
│       ├── Contracts/
│       │   ├── IFuelConsumable.cs
│       │   └── IValuable.cs
│       ├── Data/
│       │   └── taxi-park.json
│       ├── Domain/
│       │   ├── Hatchback.cs
│       │   ├── PassengerCar.cs
│       │   ├── Sedan.cs
│       │   ├── Suv.cs
│       │   ├── TaxiPark.cs
│       │   └── Vehicle.cs
│       ├── Lab5.csproj
│       └── Program.cs
├── tests/
│   └── Lab5.Tests/
│       ├── Builders/
│       ├── Configuration/
│       ├── Domain/
│       ├── Support/
│       └── Lab5.Tests.csproj
├── .editorconfig
├── .gitignore
├── Lab5.sln
└── README.md
```

## Domain model

- `Vehicle` stores common vehicle data: identifier, brand, model, manufacture year, maximum speed, fuel consumption, and market value.
- `PassengerCar` adds passenger capacity and door count.
- `Sedan` adds the comfort-package property.
- `Hatchback` adds the rear-seat folding property.
- `Suv` adds the all-wheel-drive property.
- `TaxiPark` manages the fleet, protects identifier uniqueness, and provides calculation, sorting, and search operations.
- `TaxiParkBuilder` constructs a taxi park through a fluent API.

The fuel-consumption search range is inclusive: a car whose maximum speed equals either boundary is included.

## Prerequisites

- .NET 10 SDK
- Internet connection on the first test run to restore the MSTest NuGet packages

## Build and run

Run these commands from the repository root:

```bash
dotnet restore Lab5.sln
dotnet build Lab5.sln --configuration Release
dotnet run --project src/Lab5/Lab5.csproj
```

The console program is intentionally small. It loads the JSON configuration, prints the fleet value, displays the fuel-consumption ordering, and demonstrates the speed-range search.

## Run unit tests

```bash
dotnet test Lab5.sln --configuration Release
```

The tests cover fleet-value calculation, ascending fuel sorting, inclusive speed-range search, invalid ranges, duplicate identifiers, car removal, enumeration, inheritance-specific properties, comparison and equality, Builder behavior, JSON loading, and invalid configuration data.

## Upload to GitHub

Create an empty repository on GitHub, then run the following commands from this project directory. The delivered project already contains its local Git history and uses the `main` branch:

```bash
git remote add origin https://github.com/USERNAME/REPOSITORY.git
git push -u origin main
```

Replace `USERNAME` and `REPOSITORY` with the URL of your own GitHub repository. Do not create a README, license, or `.gitignore` on GitHub before the first push, because those files are already included here. Build output and test-result folders are excluded by `.gitignore`.
