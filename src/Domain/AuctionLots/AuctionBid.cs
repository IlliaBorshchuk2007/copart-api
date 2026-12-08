namespace Domain.AuctionLots;

public sealed class AuctionBid
{
    public Guid Id { get; private set; }
    public AuctionLotId AuctionLotId { get; private set; } = AuctionLotId.Empty();
    public string BidderName { get; private set; } = string.Empty;
    public decimal Amount { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private AuctionBid() { }

    internal static AuctionBid New(AuctionLotId auctionLotId, string bidderName, decimal amount) => new()
    {
        Id = Guid.NewGuid(), AuctionLotId = auctionLotId, BidderName = bidderName,
        Amount = amount, CreatedAt = DateTime.UtcNow
    };
}
