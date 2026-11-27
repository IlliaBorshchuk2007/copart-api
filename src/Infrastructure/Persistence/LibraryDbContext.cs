using Domain.Books;
using Domain.Categories;
using Microsoft.EntityFrameworkCore;
namespace Infrastructure.Persistence;
public sealed class LibraryDbContext(DbContextOptions<LibraryDbContext> options) : DbContext(options)
{
    public DbSet<Book> Books => Set<Book>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<BookCategory> BookCategories => Set<BookCategory>();
    public DbSet<BookImage> BookImages => Set<BookImage>();
    protected override void ConfigureConventions(ModelConfigurationBuilder builder)
    {
        builder.Properties<BookId>().HaveConversion<BookIdConverter>();
        builder.Properties<CategoryId>().HaveConversion<CategoryIdConverter>();
        builder.Properties<BookImageId>().HaveConversion<BookImageIdConverter>();
        builder.Properties<DateTime>().HaveConversion<UtcDateTimeConverter>();
    }
    protected override void OnModelCreating(ModelBuilder builder) =>
        builder.ApplyConfigurationsFromAssembly(typeof(LibraryDbContext).Assembly);
}
