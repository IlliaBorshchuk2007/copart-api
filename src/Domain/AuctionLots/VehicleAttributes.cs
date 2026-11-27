namespace Domain.AuctionLots;

public sealed record VehicleAttributes
{
    public string? Make { get; private set; }
    public string? Model { get; private set; }
    public int? PublicationYear { get; private set; }

    private VehicleAttributes() { }

    public static VehicleAttributes New(string? make, string? model, int? publicationYear) => new()
    {
        Make = make,
        Model = model,
        PublicationYear = publicationYear
    };

    public static VehicleAttributes Empty() => new();
}
