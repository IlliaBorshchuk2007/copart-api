namespace Application.Errors;
public abstract record BookError
{
    public sealed record AlreadyExists(string Title) : BookError;
    public sealed record NotFound(Domain.Books.BookId Id) : BookError;
    public sealed record GroupsNotFound(IReadOnlyCollection<Domain.Categories.CategoryId> MissingIds) : BookError;
    public sealed record Unhandled(Exception Exception) : BookError;
}
