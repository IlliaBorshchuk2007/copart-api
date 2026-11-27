using Domain.VehicleCategories;
using LanguageExt;
namespace Application.Abstractions;
public interface IVehicleCategoryQueries
{
    Task<Option<VehicleCategory>> FindAsync(VehicleCategoryId id, CancellationToken ct = default);
}
