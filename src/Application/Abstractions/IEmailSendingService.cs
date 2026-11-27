using Domain.Books;
namespace Application.Abstractions;
public interface IEmailSendingService
{
    Task SendBookCreatedAsync(BookId bookId, CancellationToken ct = default);
}
