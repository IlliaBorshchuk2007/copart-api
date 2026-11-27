using Domain.AuctionLots;
namespace Application.Abstractions;
public interface IAuctionLotQueries
{
    Task<IReadOnlyList<AuctionLot>> ListAsync(CancellationToken ct = default);
}
