using Lab5.Domain;

namespace Lab5.Tests.Support;

internal static class CarFactory
{
    public static Sedan CreateSedan(
        string id = "SED-1",
        int speed = 200,
        double fuel = 7.0,
        decimal value = 20_000m)
    {
        return new Sedan(
            id,
            "Toyota",
            "Camry",
            2021,
            speed,
            fuel,
            value,
            4,
            4,
            true);
    }

    public static Hatchback CreateHatchback(
        string id = "HAT-1",
        int speed = 180,
        double fuel = 6.0,
        decimal value = 12_000m)
    {
        return new Hatchback(
            id,
            "Kia",
            "Rio",
            2020,
            speed,
            fuel,
            value,
            4,
            5,
            true);
    }

    public static Suv CreateSuv(
        string id = "SUV-1",
        int speed = 195,
        double fuel = 8.0,
        decimal value = 25_000m)
    {
        return new Suv(
            id,
            "Toyota",
            "RAV4",
            2022,
            speed,
            fuel,
            value,
            5,
            5,
            true);
    }
}
