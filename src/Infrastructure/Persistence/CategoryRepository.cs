using Application.Abstractions;
using Domain.Categories;
using LanguageExt;
using Microsoft.EntityFrameworkCore;
namespace Infrastructure.Persistence;
public sealed class CategoryRepository(LibraryDbContext db) : ICategoryRepository
{
    public async Task<Option<Category>> FindAsync(CategoryId id, CancellationToken ct = default) =>
        Prelude.Optional(await db.Categories.SingleOrDefaultAsync(x => x.Id == id, ct));
    public Task<bool> NameExistsAsync(string name, CancellationToken ct = default) => db.Categories.AnyAsync(x => x.Name == name, ct);
    public async Task<IReadOnlyCollection<CategoryId>> FindMissingIdsAsync(IEnumerable<CategoryId> ids, CancellationToken ct = default)
    {
        var requested = ids.Distinct().ToArray();
        var found = await db.Categories.Where(x => requested.Contains(x.Id)).Select(x => x.Id).ToListAsync(ct);
        return requested.Except(found).ToArray();
    }
    public void Add(Category category) => db.Categories.Add(category);
}
public sealed class CategoryQueries(LibraryDbContext db) : ICategoryQueries
{
    public async Task<Option<Category>> FindAsync(CategoryId id, CancellationToken ct = default) =>
        Prelude.Optional(await db.Categories.AsNoTracking().SingleOrDefaultAsync(x => x.Id == id, ct));
}
