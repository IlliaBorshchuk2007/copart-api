using Domain.Books;
using Domain.Categories;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
namespace Infrastructure.Persistence;
public sealed class BookIdConverter() : ValueConverter<BookId, Guid>(id => id.Value, value => new BookId(value));
public sealed class CategoryIdConverter() : ValueConverter<CategoryId, Guid>(id => id.Value, value => new CategoryId(value));
public sealed class BookImageIdConverter() : ValueConverter<BookImageId, Guid>(id => id.Value, value => new BookImageId(value));
public sealed class UtcDateTimeConverter() : ValueConverter<DateTime, DateTime>(
    value => value.Kind == DateTimeKind.Local ? value.ToUniversalTime() : DateTime.SpecifyKind(value, DateTimeKind.Utc),
    value => DateTime.SpecifyKind(value, DateTimeKind.Utc));
