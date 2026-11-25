namespace Domain.Books;

public sealed record BookAttributes
{
    public string? Author { get; private set; }
    public string? Isbn { get; private set; }
    public int? PublicationYear { get; private set; }

    private BookAttributes() { }

    public static BookAttributes New(string? author, string? isbn, int? publicationYear) => new()
    {
        Author = author,
        Isbn = isbn,
        PublicationYear = publicationYear
    };

    public static BookAttributes Empty() => new();
}
