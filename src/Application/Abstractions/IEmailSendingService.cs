using Domain.AuctionLots;
namespace Application.Abstractions;
public interface IEmailSendingService
{
    Task SendLotCreatedAsync(AuctionLotId lotId, CancellationToken ct = default);
}
