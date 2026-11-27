using Application.Abstractions;
using Domain.AuctionLots;
using Microsoft.Extensions.Logging;
namespace Infrastructure.Services;
// Deliberately nonpersistent development stubs; replace in production.
public sealed class StubFileStorage(ILogger<StubFileStorage> logger) : IFileStorage
{
    public async Task StoreAsync(string path, Stream content, CancellationToken ct = default)
    {
        await content.CopyToAsync(Stream.Null, ct);
        logger.LogInformation("File storage stub consumed upload at {Path}", path);
    }
}
public sealed class StubEmailSendingService(ILogger<StubEmailSendingService> logger) : IEmailSendingService
{
    public Task SendLotCreatedAsync(AuctionLotId bookId, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        logger.LogInformation("Notification stub: book {AuctionLotId} created", bookId.Value);
        return Task.CompletedTask;
    }
}
