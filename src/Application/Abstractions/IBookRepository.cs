using Domain.Books;
using LanguageExt;
namespace Application.Abstractions;
public interface IBookRepository
{
    Task<Option<Book>> FindAsync(BookId id, CancellationToken ct = default);
    Task<bool> TitleExistsAsync(string title, Option<BookId> exceptId, CancellationToken ct = default);
    void Add(Book book);
    void Remove(Book book);
}
