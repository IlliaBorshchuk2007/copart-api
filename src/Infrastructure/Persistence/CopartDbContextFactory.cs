using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
namespace Infrastructure.Persistence;
public sealed class CopartDbContextFactory : IDesignTimeDbContextFactory<CopartDbContext>
{
    public CopartDbContext CreateDbContext(string[] args)
    {
        var connection = Environment.GetEnvironmentVariable("ConnectionStrings__Database")
            ?? throw new InvalidOperationException("Set ConnectionStrings__Database before using dotnet ef.");
        return new CopartDbContext(new DbContextOptionsBuilder<CopartDbContext>()
            .UseNpgsql(connection).UseSnakeCaseNamingConvention().Options);
    }
}
