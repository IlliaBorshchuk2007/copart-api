namespace Domain.AuctionLots;

public sealed class WatchlistEntry
{
    public Guid Id { get; private set; }
    public string MemberName { get; private set; } = string.Empty;
    public AuctionLotId AuctionLotId { get; private set; } = AuctionLotId.Empty();
    public AuctionLot AuctionLot { get; private set; } = null!;
    public DateTime CreatedAt { get; private set; }

    private WatchlistEntry() { }

    public static WatchlistEntry New(string memberName, AuctionLotId auctionLotId) => new()
    {
        Id = Guid.NewGuid(), MemberName = memberName, AuctionLotId = auctionLotId, CreatedAt = DateTime.UtcNow
    };
}
