namespace Domain.AuctionLots;

public sealed record AuctionLotId(Guid Value)
{
    public static AuctionLotId New() => new(Guid.NewGuid());
    public static AuctionLotId Empty() => new(Guid.Empty);
}
