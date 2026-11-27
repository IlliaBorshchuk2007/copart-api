using Domain.Books;
namespace Application.Abstractions;
public interface IBookQueries
{
    Task<IReadOnlyList<Book>> ListAsync(CancellationToken ct = default);
}
