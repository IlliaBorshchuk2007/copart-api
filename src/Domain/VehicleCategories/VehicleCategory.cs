namespace Domain.VehicleCategories;

public sealed class VehicleCategory
{
    public VehicleCategoryId Id { get; private set; } = VehicleCategoryId.Empty();
    public string Name { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; }

    private VehicleCategory() { }

    public static VehicleCategory New(string name) => new()
    {
        Id = VehicleCategoryId.New(),
        Name = name,
        CreatedAt = DateTime.UtcNow
    };
}
