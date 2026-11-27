using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
namespace Infrastructure.Persistence;
public sealed class LibraryDbContextFactory : IDesignTimeDbContextFactory<LibraryDbContext>
{
    public LibraryDbContext CreateDbContext(string[] args)
    {
        var connection = Environment.GetEnvironmentVariable("ConnectionStrings__Database")
            ?? throw new InvalidOperationException("Set ConnectionStrings__Database before using dotnet ef.");
        return new LibraryDbContext(new DbContextOptionsBuilder<LibraryDbContext>()
            .UseNpgsql(connection).UseSnakeCaseNamingConvention().Options);
    }
}
