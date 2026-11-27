namespace Domain.AuctionLots;

public sealed record VehicleAttributes
{
    public string? Author { get; private set; }
    public string? Isbn { get; private set; }
    public int? PublicationYear { get; private set; }

    private VehicleAttributes() { }

    public static VehicleAttributes New(string? author, string? isbn, int? publicationYear) => new()
    {
        Author = author,
        Isbn = isbn,
        PublicationYear = publicationYear
    };

    public static VehicleAttributes Empty() => new();
}
