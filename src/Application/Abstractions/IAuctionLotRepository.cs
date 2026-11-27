using Domain.AuctionLots;
using LanguageExt;
namespace Application.Abstractions;
public interface IAuctionLotRepository
{
    Task<Option<AuctionLot>> FindAsync(AuctionLotId id, CancellationToken ct = default);
    Task<bool> TitleExistsAsync(string title, Option<AuctionLotId> exceptId, CancellationToken ct = default);
    void Add(AuctionLot book);
    void Remove(AuctionLot book);
}
