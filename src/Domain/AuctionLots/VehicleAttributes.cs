namespace Domain.AuctionLots;

public sealed record VehicleAttributes
{
    public string? Make { get; private set; }
    public string? Model { get; private set; }
    public int? Year { get; private set; }

    public int? Mileage { get; private set; }

    private VehicleAttributes() { }

    public static VehicleAttributes New(string? make, string? model, int? year, int? mileage = null) => new()
    {
        Make = make,
        Model = model,
        Year = year,
        Mileage = mileage
    };

    public static VehicleAttributes Empty() => new();
}
