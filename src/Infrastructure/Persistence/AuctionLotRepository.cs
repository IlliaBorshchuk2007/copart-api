using Application.Abstractions;
using Domain.AuctionLots;
using LanguageExt;
using Microsoft.EntityFrameworkCore;
namespace Infrastructure.Persistence;
public sealed class AuctionLotRepository(CopartDbContext db) : IAuctionLotRepository
{
    public async Task<Option<AuctionLot>> FindAsync(AuctionLotId id, CancellationToken ct = default) =>
        Prelude.Optional(await db.AuctionLots.Include(x => x.Categories).Include(x => x.Images).Include(x => x.Bids).AsSplitQuery().SingleOrDefaultAsync(x => x.Id == id, ct));
    public Task<bool> TitleExistsAsync(string title, Option<AuctionLotId> exceptId, CancellationToken ct = default) =>
        exceptId.Match(id => db.AuctionLots.AnyAsync(x => x.Title == title && x.Id != id, ct),
            () => db.AuctionLots.AnyAsync(x => x.Title == title, ct));
    public void Add(AuctionLot book) => db.AuctionLots.Add(book);
    public void Remove(AuctionLot book) => db.AuctionLots.Remove(book);
}
public sealed class AuctionLotQueries(CopartDbContext db) : IAuctionLotQueries
{
    public async Task<IReadOnlyList<AuctionLot>> ListAsync(CancellationToken ct = default) =>
        await db.AuctionLots.AsNoTracking().Include(x => x.Categories).ThenInclude(x => x.VehicleCategory).Include(x => x.Bids)
            .OrderBy(x => x.Title).ToListAsync(ct);
}
