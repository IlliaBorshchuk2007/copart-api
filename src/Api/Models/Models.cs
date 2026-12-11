using System.ComponentModel.DataAnnotations;
using Application.Commands;
using Domain.AuctionLots;
using Domain.VehicleCategories;
namespace Api.Models;
public sealed record VehicleAttributesDto(string? Make, string? Model, int? Year, int? Mileage, string? Vin = null,
    string? PrimaryDamage = null, string? Location = null, bool IsRunAndDrive = false, decimal? EstimatedRepairCost = null)
{
    public VehicleAttributes ToDomainModel() => VehicleAttributes.New(Make,Model,Year,Mileage,Vin,PrimaryDamage,Location,IsRunAndDrive,EstimatedRepairCost);
    public static VehicleAttributesDto FromDomainModel(VehicleAttributes value) => new(value.Make,value.Model,value.Year,value.Mileage,
        value.Vin,value.PrimaryDamage,value.Location,value.IsRunAndDrive,value.EstimatedRepairCost);
}
public sealed record CreateCategoryRequest([Required] string Name);
public sealed record LotRequest([Required] string Title, [Required] string Description,
    [Required] Guid[] CategoryIds, VehicleAttributesDto? Attributes, decimal StartingPrice = 1000m)
{
    public LotDetails ToCommandDetails() => new(Title,Description,CategoryIds,Attributes?.ToDomainModel() ?? VehicleAttributes.Empty(),StartingPrice);
}
public sealed record UpdateLotRequest(Guid Id, [Required] string Title, [Required] string Description,
    [Required] Guid[] CategoryIds, VehicleAttributesDto? Attributes)
{
    public UpdateAuctionLot ToCommand() => new(Id,new(Title,Description,CategoryIds,Attributes?.ToDomainModel() ?? VehicleAttributes.Empty()));
}
public sealed record CategoryResponse(Guid Id, string Name, DateTime CreatedAt)
{
    public static CategoryResponse FromDomainModel(VehicleCategory category) => new(category.Id.Value,category.Name,category.CreatedAt);
}
public sealed record LotResponse(Guid Id, string Title, string Description, DateTime CreatedAt, DateTime? UpdatedAt,
    VehicleAttributesDto Attributes, Guid[] CategoryIds, decimal StartingPrice, decimal CurrentPrice, DateTime AuctionEndsAt, string Status, AuctionBidResponse[] Bids)
{
    public static LotResponse FromDomainModel(AuctionLot lot) => new(lot.Id.Value,lot.Title,lot.Description,
        lot.CreatedAt,lot.UpdatedAt,VehicleAttributesDto.FromDomainModel(lot.Attributes),lot.Categories.Select(x => x.VehicleCategoryId.Value).ToArray(),
        lot.StartingPrice,lot.CurrentPrice,lot.AuctionEndsAt,lot.Status.ToString(),lot.Bids.OrderByDescending(x => x.Amount).Select(AuctionBidResponse.FromDomainModel).ToArray());
}
public sealed record LotListResponse(Guid Id, string Title, string Description, DateTime CreatedAt, DateTime? UpdatedAt,
    VehicleAttributesDto Attributes, CategoryResponse[] Categories, decimal StartingPrice, decimal CurrentPrice, DateTime AuctionEndsAt, string Status, AuctionBidResponse[] Bids)
{
    public static LotListResponse FromDomainModel(AuctionLot lot) => new(lot.Id.Value,lot.Title,lot.Description,
        lot.CreatedAt,lot.UpdatedAt,VehicleAttributesDto.FromDomainModel(lot.Attributes),
        lot.Categories.Select(x => CategoryResponse.FromDomainModel(x.VehicleCategory)).ToArray(),lot.StartingPrice,lot.CurrentPrice,
        lot.AuctionEndsAt,lot.Status.ToString(),lot.Bids.OrderByDescending(x => x.Amount).Select(AuctionBidResponse.FromDomainModel).ToArray());
}
public sealed record AuctionBidRequest([Required] string BidderName, decimal Amount);
public sealed record WatchlistRequest([Required] string MemberName);
public sealed record BuyNowRequest([Required] string BuyerName, decimal Amount);
public sealed record LotSearchQuery(string? Search, string? Make, string? Model, int? YearFrom, int? YearTo,
    decimal? PriceFrom, decimal? PriceTo, Guid? CategoryId, string? Status, string? SortBy = "endingSoon");
public sealed record AuctionFeeQuote(decimal VehiclePrice, decimal AuctionFee, decimal EstimatedDelivery, decimal Total);
public sealed record AuctionBidResponse(Guid Id, string BidderName, decimal Amount, DateTime CreatedAt)
{
    public static AuctionBidResponse FromDomainModel(AuctionBid bid) => new(bid.Id,bid.BidderName,bid.Amount,bid.CreatedAt);
}
public sealed record ImageResponse(Guid Id, Guid LotId, string OriginalName)
{
    public static ImageResponse FromDomainModel(LotImage image) => new(image.Id.Value,image.AuctionLotId.Value,image.OriginalName);
}
public sealed record UploadImageRequest([Required] IFormFile File);

