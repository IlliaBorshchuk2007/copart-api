namespace Domain.Categories;

public sealed class Category
{
    public CategoryId Id { get; private set; } = CategoryId.Empty();
    public string Name { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; }

    private Category() { }

    public static Category New(string name) => new()
    {
        Id = CategoryId.New(),
        Name = name,
        CreatedAt = DateTime.UtcNow
    };
}
