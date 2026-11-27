using Domain.AuctionLots;
namespace Application.Abstractions;
public interface IEmailSendingService
{
    Task SendLotCreatedAsync(AuctionLotId bookId, CancellationToken ct = default);
}
