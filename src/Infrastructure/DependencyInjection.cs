using Application.Abstractions;
using Infrastructure.Persistence;
using Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
namespace Infrastructure;
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        var connection = configuration.GetConnectionString("Database")
            ?? throw new InvalidOperationException("ConnectionStrings:Database is required.");
        services.AddDbContext<CopartDbContext>(options => options.UseNpgsql(connection).UseSnakeCaseNamingConvention());
        services.AddScoped<IVehicleCategoryRepository, VehicleCategoryRepository>();
        services.AddScoped<IVehicleCategoryQueries, VehicleCategoryQueries>();
        services.AddScoped<IAuctionLotRepository, AuctionLotRepository>();
        services.AddScoped<IAuctionLotQueries, AuctionLotQueries>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IFileStorage, StubFileStorage>();
        services.AddScoped<IEmailSendingService, StubEmailSendingService>();
        return services;
    }
    public static async Task ApplyDatabaseMigrationsAsync(this IServiceProvider services, CancellationToken ct = default)
    {
        await using var scope = services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<CopartDbContext>().Database.MigrateAsync(ct);
    }
}
