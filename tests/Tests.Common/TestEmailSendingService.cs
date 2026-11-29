using Application.Abstractions;
using Domain.AuctionLots;

namespace Tests.Common;

public sealed class TestEmailSendingService : IEmailSendingService
{
    public List<AuctionLotId> SentLots { get; } = [];

    public Task SendLotCreatedAsync(AuctionLotId lotId, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        SentLots.Add(lotId);
        return Task.CompletedTask;
    }
}
