using System.ComponentModel.DataAnnotations;
using Application.Commands;
using Domain.AuctionLots;
using Domain.VehicleCategories;
namespace Api.Models;
public sealed record VehicleAttributesDto(string? Make, string? Model, int? Year, int? Mileage)
{
    public VehicleAttributes ToDomainModel() => VehicleAttributes.New(Make,Model,Year,Mileage);
    public static VehicleAttributesDto FromDomainModel(VehicleAttributes value) => new(value.Make,value.Model,value.Year,value.Mileage);
}
public sealed record CreateCategoryRequest([property: Required] string Name);
public sealed record LotRequest([property: Required] string Title, [property: Required] string Description,
    [property: Required] Guid[] CategoryIds, VehicleAttributesDto? Attributes)
{
    public LotDetails ToCommandDetails() => new(Title,Description,CategoryIds,Attributes?.ToDomainModel() ?? VehicleAttributes.Empty());
}
public sealed record UpdateLotRequest(Guid Id, [property: Required] string Title, [property: Required] string Description,
    [property: Required] Guid[] CategoryIds, VehicleAttributesDto? Attributes)
{
    public UpdateAuctionLot ToCommand() => new(Id,new(Title,Description,CategoryIds,Attributes?.ToDomainModel() ?? VehicleAttributes.Empty()));
}
public sealed record CategoryResponse(Guid Id, string Name, DateTime CreatedAt)
{
    public static CategoryResponse FromDomainModel(VehicleCategory category) => new(category.Id.Value,category.Name,category.CreatedAt);
}
public sealed record LotResponse(Guid Id, string Title, string Description, DateTime CreatedAt, DateTime? UpdatedAt,
    VehicleAttributesDto Attributes, Guid[] CategoryIds)
{
    public static LotResponse FromDomainModel(AuctionLot lot) => new(lot.Id.Value,lot.Title,lot.Description,
        lot.CreatedAt,lot.UpdatedAt,VehicleAttributesDto.FromDomainModel(lot.Attributes),lot.Categories.Select(x => x.VehicleCategoryId.Value).ToArray());
}
public sealed record LotListResponse(Guid Id, string Title, string Description, DateTime CreatedAt, DateTime? UpdatedAt,
    VehicleAttributesDto Attributes, CategoryResponse[] Categories)
{
    public static LotListResponse FromDomainModel(AuctionLot lot) => new(lot.Id.Value,lot.Title,lot.Description,
        lot.CreatedAt,lot.UpdatedAt,VehicleAttributesDto.FromDomainModel(lot.Attributes),
        lot.Categories.Select(x => CategoryResponse.FromDomainModel(x.VehicleCategory)).ToArray());
}
public sealed record ImageResponse(Guid Id, Guid LotId, string OriginalName)
{
    public static ImageResponse FromDomainModel(LotImage image) => new(image.Id.Value,image.AuctionLotId.Value,image.OriginalName);
}
public sealed record UploadImageRequest([property: Required] IFormFile File);
