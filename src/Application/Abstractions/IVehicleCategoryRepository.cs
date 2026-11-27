using Domain.VehicleCategories;
using LanguageExt;
namespace Application.Abstractions;
public interface IVehicleCategoryRepository
{
    Task<Option<VehicleCategory>> FindAsync(VehicleCategoryId id, CancellationToken ct = default);
    Task<bool> NameExistsAsync(string name, CancellationToken ct = default);
    Task<IReadOnlyCollection<VehicleCategoryId>> FindMissingIdsAsync(IEnumerable<VehicleCategoryId> ids, CancellationToken ct = default);
    void Add(VehicleCategory category);
}
