using Domain.AuctionLots;
using Domain.VehicleCategories;

namespace Tests.Data;

public static class CopartData
{
    public static VehicleCategory Category(string? name = null) =>
        VehicleCategory.New(name ?? $"Category {Guid.NewGuid():N}");

    public static AuctionLot Lot(string? title = null) =>
        AuctionLot.New(title ?? $"2021 Toyota RAV4 - {Guid.NewGuid():N}",
            "Repairable vehicle with front damage.",
            VehicleAttributes.New("Toyota", "RAV4", 2021, 52_000));
}
