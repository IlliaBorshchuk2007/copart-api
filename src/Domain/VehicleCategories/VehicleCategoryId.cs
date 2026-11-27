namespace Domain.VehicleCategories;

public sealed record VehicleCategoryId(Guid Value)
{
    public static VehicleCategoryId New() => new(Guid.NewGuid());
    public static VehicleCategoryId Empty() => new(Guid.Empty);
}
