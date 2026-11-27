using Domain.Categories;
using LanguageExt;
namespace Application.Abstractions;
public interface ICategoryRepository
{
    Task<Option<Category>> FindAsync(CategoryId id, CancellationToken ct = default);
    Task<bool> NameExistsAsync(string name, CancellationToken ct = default);
    Task<IReadOnlyCollection<CategoryId>> FindMissingIdsAsync(IEnumerable<CategoryId> ids, CancellationToken ct = default);
    void Add(Category category);
}
