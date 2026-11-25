using Domain.Categories;

namespace Domain.Books;

public sealed class BookCategory
{
    public BookId BookId { get; private set; } = BookId.Empty();
    public CategoryId CategoryId { get; private set; } = CategoryId.Empty();
    public Book Book { get; private set; } = null!;
    public Category Category { get; private set; } = null!;

    private BookCategory() { }

    public static BookCategory New(BookId bookId, CategoryId categoryId) => new()
    {
        BookId = bookId,
        CategoryId = categoryId
    };
}
