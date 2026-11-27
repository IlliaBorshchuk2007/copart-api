using Domain.AuctionLots;
using Domain.VehicleCategories;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
namespace Infrastructure.Persistence;
public sealed class AuctionLotIdConverter() : ValueConverter<AuctionLotId, Guid>(id => id.Value, value => new AuctionLotId(value));
public sealed class VehicleCategoryIdConverter() : ValueConverter<VehicleCategoryId, Guid>(id => id.Value, value => new VehicleCategoryId(value));
public sealed class LotImageIdConverter() : ValueConverter<LotImageId, Guid>(id => id.Value, value => new LotImageId(value));
public sealed class UtcDateTimeConverter() : ValueConverter<DateTime, DateTime>(
    value => value.Kind == DateTimeKind.Local ? value.ToUniversalTime() : DateTime.SpecifyKind(value, DateTimeKind.Utc),
    value => DateTime.SpecifyKind(value, DateTimeKind.Utc));
