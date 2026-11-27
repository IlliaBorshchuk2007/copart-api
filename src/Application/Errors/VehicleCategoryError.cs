namespace Application.Errors;
public abstract record VehicleCategoryError
{
    public sealed record AlreadyExists(string Name) : VehicleCategoryError;
    public sealed record NotFound(Domain.VehicleCategories.VehicleCategoryId Id) : VehicleCategoryError;
    public sealed record Unhandled(Exception Exception) : VehicleCategoryError;
}
