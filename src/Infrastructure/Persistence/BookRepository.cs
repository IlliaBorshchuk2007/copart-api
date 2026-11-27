using Application.Abstractions;
using Domain.Books;
using LanguageExt;
using Microsoft.EntityFrameworkCore;
namespace Infrastructure.Persistence;
public sealed class BookRepository(LibraryDbContext db) : IBookRepository
{
    public async Task<Option<Book>> FindAsync(BookId id, CancellationToken ct = default) =>
        Prelude.Optional(await db.Books.Include(x => x.Categories).Include(x => x.Images).AsSplitQuery().SingleOrDefaultAsync(x => x.Id == id, ct));
    public Task<bool> TitleExistsAsync(string title, Option<BookId> exceptId, CancellationToken ct = default) =>
        exceptId.Match(id => db.Books.AnyAsync(x => x.Title == title && x.Id != id, ct),
            () => db.Books.AnyAsync(x => x.Title == title, ct));
    public void Add(Book book) => db.Books.Add(book);
    public void Remove(Book book) => db.Books.Remove(book);
}
public sealed class BookQueries(LibraryDbContext db) : IBookQueries
{
    public async Task<IReadOnlyList<Book>> ListAsync(CancellationToken ct = default) =>
        await db.Books.AsNoTracking().Include(x => x.Categories).ThenInclude(x => x.Category)
            .OrderBy(x => x.Title).ToListAsync(ct);
}
