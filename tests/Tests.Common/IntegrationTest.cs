using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Tests.Common;

public abstract class IntegrationTest : IAsyncLifetime
{
    protected IntegrationTest(CopartWebApplicationFactory factory)
    {
        Factory = factory;
        Client = factory.CreateClient();
    }

    protected CopartWebApplicationFactory Factory { get; }
    protected HttpClient Client { get; }

    protected async Task<T> InDb<T>(Func<CopartDbContext, Task<T>> action)
    {
        await using var scope = Factory.Services.CreateAsyncScope();
        return await action(scope.ServiceProvider.GetRequiredService<CopartDbContext>());
    }

    public virtual async Task InitializeAsync()
    {
        await InDb(async db =>
        {
            await db.Database.MigrateAsync();
            await db.LotImages.ExecuteDeleteAsync();
            await db.LotCategories.ExecuteDeleteAsync();
            await db.AuctionLots.ExecuteDeleteAsync();
            await db.VehicleCategories.ExecuteDeleteAsync();
            return 0;
        });
        Factory.Notifications.SentLots.Clear();
    }

    public virtual Task DisposeAsync() => Task.CompletedTask;
}
