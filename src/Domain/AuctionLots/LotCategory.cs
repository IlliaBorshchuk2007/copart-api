using Domain.VehicleCategories;

namespace Domain.AuctionLots;

public sealed class LotCategory
{
    public AuctionLotId AuctionLotId { get; private set; } = AuctionLotId.Empty();
    public VehicleCategoryId VehicleCategoryId { get; private set; } = VehicleCategoryId.Empty();
    public AuctionLot AuctionLot { get; private set; } = null!;
    public VehicleCategory VehicleCategory { get; private set; } = null!;

    private LotCategory() { }

    public static LotCategory New(AuctionLotId bookId, VehicleCategoryId categoryId) => new()
    {
        AuctionLotId = bookId,
        VehicleCategoryId = categoryId
    };
}
