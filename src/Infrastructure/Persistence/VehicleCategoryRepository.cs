using Application.Abstractions;
using Domain.VehicleCategories;
using LanguageExt;
using Microsoft.EntityFrameworkCore;
namespace Infrastructure.Persistence;
public sealed class VehicleCategoryRepository(CopartDbContext db) : IVehicleCategoryRepository
{
    public async Task<Option<VehicleCategory>> FindAsync(VehicleCategoryId id, CancellationToken ct = default) =>
        Prelude.Optional(await db.VehicleCategories.SingleOrDefaultAsync(x => x.Id == id, ct));
    public Task<bool> NameExistsAsync(string name, CancellationToken ct = default) => db.VehicleCategories.AnyAsync(x => x.Name == name, ct);
    public async Task<IReadOnlyCollection<VehicleCategoryId>> FindMissingIdsAsync(IEnumerable<VehicleCategoryId> ids, CancellationToken ct = default)
    {
        var requested = ids.Distinct().ToArray();
        var found = await db.VehicleCategories.Where(x => requested.Contains(x.Id)).Select(x => x.Id).ToListAsync(ct);
        return requested.Except(found).ToArray();
    }
    public void Add(VehicleCategory category) => db.VehicleCategories.Add(category);
}
public sealed class VehicleCategoryQueries(CopartDbContext db) : IVehicleCategoryQueries
{
    public async Task<Option<VehicleCategory>> FindAsync(VehicleCategoryId id, CancellationToken ct = default) =>
        Prelude.Optional(await db.VehicleCategories.AsNoTracking().SingleOrDefaultAsync(x => x.Id == id, ct));
}
