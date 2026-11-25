namespace Domain.Books;

public sealed class BookImage
{
    public BookImageId Id { get; private set; } = BookImageId.Empty();
    public string OriginalName { get; private set; } = string.Empty;
    public BookId BookId { get; private set; } = BookId.Empty();
    public Book Book { get; private set; } = null!;

    private BookImage() { }

    public static BookImage New(string originalName, BookId bookId) => new()
    {
        Id = BookImageId.New(),
        OriginalName = originalName,
        BookId = bookId
    };
}
