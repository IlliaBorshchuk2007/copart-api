namespace Domain.AuctionLots;

public sealed class LotImage
{
    public LotImageId Id { get; private set; } = LotImageId.Empty();
    public string OriginalName { get; private set; } = string.Empty;
    public AuctionLotId AuctionLotId { get; private set; } = AuctionLotId.Empty();
    public AuctionLot AuctionLot { get; private set; } = null!;

    private LotImage() { }

    public static LotImage New(string originalName, AuctionLotId bookId) => new()
    {
        Id = LotImageId.New(),
        OriginalName = originalName,
        AuctionLotId = bookId
    };
}
