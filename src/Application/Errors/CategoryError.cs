namespace Application.Errors;
public abstract record CategoryError
{
    public sealed record AlreadyExists(string Name) : CategoryError;
    public sealed record NotFound(Domain.Categories.CategoryId Id) : CategoryError;
    public sealed record Unhandled(Exception Exception) : CategoryError;
}
