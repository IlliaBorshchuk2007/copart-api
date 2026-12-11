using Api.Models;
using Domain.AuctionLots;
using Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api.Controllers;

[ApiController]
[Route("watchlist")]
public sealed class WatchlistController(CopartDbContext db) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(LotListResponse[]), StatusCodes.Status200OK)]
    public async Task<IActionResult> List([FromQuery] string memberName, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(memberName)) return BadRequest("memberName is required.");
        var lots = await db.WatchlistEntries.AsNoTracking().Where(x => x.MemberName == memberName)
            .Include(x => x.AuctionLot).ThenInclude(x => x.Categories).ThenInclude(x => x.VehicleCategory)
            .Include(x => x.AuctionLot).ThenInclude(x => x.Bids).Select(x => x.AuctionLot).ToListAsync(ct);
        return Ok(lots.Select(LotListResponse.FromDomainModel));
    }

    [HttpPost("{lotId:guid}")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<IActionResult> Add(Guid lotId, WatchlistRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.MemberName)) return BadRequest("memberName is required.");
        var id = new AuctionLotId(lotId);
        if (!await db.AuctionLots.AnyAsync(x => x.Id == id, ct)) return NotFound();
        if (await db.WatchlistEntries.AnyAsync(x => x.MemberName == request.MemberName && x.AuctionLotId == id, ct)) return Conflict("Lot is already in this member's watchlist.");
        db.WatchlistEntries.Add(WatchlistEntry.New(request.MemberName, id));
        await db.SaveChangesAsync(ct);
        return StatusCode(StatusCodes.Status201Created);
    }

    [HttpDelete("{lotId:guid}")]
    public async Task<IActionResult> Remove(Guid lotId, [FromQuery] string memberName, CancellationToken ct)
    {
        var item = await db.WatchlistEntries.SingleOrDefaultAsync(x => x.MemberName == memberName && x.AuctionLotId == new AuctionLotId(lotId), ct);
        if (item is null) return NotFound();
        db.WatchlistEntries.Remove(item);
        await db.SaveChangesAsync(ct);
        return NoContent();
    }
}
