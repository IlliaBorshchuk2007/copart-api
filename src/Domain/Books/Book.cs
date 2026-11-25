namespace Domain.Books;

public sealed class Book
{
    public BookId Id { get; private set; } = BookId.Empty();
    public string Title { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    public BookAttributes Attributes { get; private set; } = BookAttributes.Empty();

    private Book() { }

    public static Book New(string title, string description, BookAttributes attributes) => new()
    {
        Id = BookId.New(),
        Title = title,
        Description = description,
        Attributes = attributes,
        CreatedAt = DateTime.UtcNow
    };

    public void UpdateDetails(string title, string description, BookAttributes attributes)
    {
        Title = title;
        Description = description;
        Attributes = attributes;
        UpdatedAt = DateTime.UtcNow;
    }
}
