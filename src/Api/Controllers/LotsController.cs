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
    public async Task<IActionResult> List(CancellationToken ct) =>
        Ok((await queries.ListAsync(ct)).Select(LotListResponse.FromDomainModel).ToArray());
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
