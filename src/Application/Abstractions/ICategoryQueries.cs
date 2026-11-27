using Domain.Categories;
using LanguageExt;
namespace Application.Abstractions;
public interface ICategoryQueries
{
    Task<Option<Category>> FindAsync(CategoryId id, CancellationToken ct = default);
}
