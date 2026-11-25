using Domain.Categories;

namespace Domain.Books;

public sealed class Book
{
    private readonly List<BookCategory> _categories = [];

    public IReadOnlyCollection<BookCategory> Categories => _categories.AsReadOnly();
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

    public void SyncCategories(IEnumerable<CategoryId> categoryIds)
    {
        var desiredIds = categoryIds.ToHashSet();
        _categories.RemoveAll(link => !desiredIds.Contains(link.CategoryId));
        var existingIds = _categories.Select(link => link.CategoryId).ToHashSet();
        foreach (var categoryId in desiredIds.Except(existingIds))
        {
            _categories.Add(BookCategory.New(Id, categoryId));
        }
    }
}
