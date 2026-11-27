namespace Domain.AuctionLots;

public sealed record VehicleAttributes
{
    public string? Make { get; private set; }
    public string? Model { get; private set; }
    public int? Year { get; private set; }

    private VehicleAttributes() { }

    public static VehicleAttributes New(string? make, string? model, int? year) => new()
    {
        Make = make,
        Model = model,
        Year = year
    };

    public static VehicleAttributes Empty() => new();
}
