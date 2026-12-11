using Application.Abstractions;
using Application.Commands;
using Api.Errors;
using Api.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
namespace Api.Controllers;
[ApiController]
[Route("lots")]
public sealed class LotsController(ISender sender, IAuctionLotQueries queries, ILogger<LotsController> logger) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(LotListResponse[]), StatusCodes.Status200OK)]
    public async Task<IActionResult> List([FromQuery] LotSearchQuery query, CancellationToken ct)
    {
        var lots = await queries.ListAsync(ct);
        var filtered = lots.Where(lot =>
            (string.IsNullOrWhiteSpace(query.Search) || lot.Title.Contains(query.Search, StringComparison.OrdinalIgnoreCase) || lot.Description.Contains(query.Search, StringComparison.OrdinalIgnoreCase)) &&
            (string.IsNullOrWhiteSpace(query.Make) || string.Equals(lot.Attributes.Make, query.Make, StringComparison.OrdinalIgnoreCase)) &&
            (string.IsNullOrWhiteSpace(query.Model) || string.Equals(lot.Attributes.Model, query.Model, StringComparison.OrdinalIgnoreCase)) &&
            (!query.YearFrom.HasValue || lot.Attributes.Year >= query.YearFrom) && (!query.YearTo.HasValue || lot.Attributes.Year <= query.YearTo) &&
            (!query.PriceFrom.HasValue || lot.CurrentPrice >= query.PriceFrom) && (!query.PriceTo.HasValue || lot.CurrentPrice <= query.PriceTo) &&
            (!query.CategoryId.HasValue || lot.Categories.Any(category => category.VehicleCategoryId.Value == query.CategoryId)) &&
            (string.IsNullOrWhiteSpace(query.Status) || string.Equals(lot.Status.ToString(), query.Status, StringComparison.OrdinalIgnoreCase)));
        filtered = query.SortBy?.ToLowerInvariant() switch
        {
            "priceasc" => filtered.OrderBy(x => x.CurrentPrice), "pricedesc" => filtered.OrderByDescending(x => x.CurrentPrice),
            "newest" => filtered.OrderByDescending(x => x.CreatedAt), _ => filtered.OrderBy(x => x.AuctionEndsAt)
        };
        return Ok(filtered.Select(LotListResponse.FromDomainModel).ToArray());
    }
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(LotResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get(Guid id, CancellationToken ct)
    {
        var lot = (await queries.ListAsync(ct)).SingleOrDefault(x => x.Id.Value == id);
        return lot is null ? NotFound() : Ok(LotResponse.FromDomainModel(lot));
    }
    [HttpGet("{id:guid}/bids")]
    public async Task<IActionResult> BidHistory(Guid id, CancellationToken ct)
    {
        var lot = (await queries.ListAsync(ct)).SingleOrDefault(x => x.Id.Value == id);
        return lot is null ? NotFound() : Ok(lot.Bids.OrderByDescending(x => x.Amount).Select(AuctionBidResponse.FromDomainModel));
    }
    [HttpPost]
    public async Task<IActionResult> Create(LotRequest request, CancellationToken ct) =>
        (await sender.Send(new CreateAuctionLot(request.ToCommandDetails()),ct)).Match<IActionResult>(
            lot => StatusCode(201,LotResponse.FromDomainModel(lot)), error => error.ToHttp(logger));
    [HttpPut]
    public async Task<IActionResult> Update(UpdateLotRequest request, CancellationToken ct) =>
        (await sender.Send(request.ToCommand(),ct)).Match<IActionResult>(
            lot => Ok(LotResponse.FromDomainModel(lot)), error => error.ToHttp(logger));
    [HttpPost("{id}/bids")]
    public async Task<IActionResult> PlaceBid(Guid id, AuctionBidRequest request, CancellationToken ct) =>
        (await sender.Send(new PlaceAuctionBid(id, request.BidderName, request.Amount), ct)).Match<IActionResult>(
            bid => StatusCode(201, AuctionBidResponse.FromDomainModel(bid)), error => error.ToHttp(logger));
    [HttpPost("{id:guid}/buy-now")]
    public async Task<IActionResult> BuyNow(Guid id, BuyNowRequest request, CancellationToken ct) =>
        (await sender.Send(new BuyNowAuctionLot(id, request.BuyerName, request.Amount), ct)).Match<IActionResult>(
            bid => StatusCode(201, AuctionBidResponse.FromDomainModel(bid)), error => error.ToHttp(logger));
    [HttpGet("fee-quote")]
    public IActionResult FeeQuote([FromQuery] decimal vehiclePrice, [FromQuery] decimal distanceKm = 0m)
    {
        if (vehiclePrice <= 0 || distanceKm < 0) return BadRequest("vehiclePrice must be positive and distanceKm cannot be negative.");
        var auctionFee = Math.Round(Math.Max(250m, vehiclePrice * 0.10m), 2);
        var delivery = Math.Round(distanceKm * 0.65m, 2);
        return Ok(new AuctionFeeQuote(vehiclePrice, auctionFee, delivery, vehiclePrice + auctionFee + delivery));
    }
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct) =>
        (await sender.Send(new DeleteAuctionLot(id),ct)).Match<IActionResult>(_ => NoContent(),error => error.ToHttp(logger));
    [HttpPost("{id}/images")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(11 * 1024 * 1024)]
    public async Task<IActionResult> Upload(Guid id, [FromForm] UploadImageRequest request, CancellationToken ct)
    {
        await using var stream = request.File.OpenReadStream();
        return (await sender.Send(new UploadLotImage(id,request.File.FileName,stream,request.File.Length),ct))
            .Match<IActionResult>(image => StatusCode(201,ImageResponse.FromDomainModel(image)),error => error.ToHttp(logger));
    }
}
