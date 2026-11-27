namespace Domain.AuctionLots;

public sealed record LotImageId(Guid Value)
{
    public static LotImageId New() => new(Guid.NewGuid());
    public static LotImageId Empty() => new(Guid.Empty);
}
