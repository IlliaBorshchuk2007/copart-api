namespace Domain.Books;

public sealed record BookImageId(Guid Value)
{
    public static BookImageId New() => new(Guid.NewGuid());
    public static BookImageId Empty() => new(Guid.Empty);
}
