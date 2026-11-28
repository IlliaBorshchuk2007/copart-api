using Application.Abstractions;
using Application.Errors;
using Domain.AuctionLots;
using Domain.VehicleCategories;
using FluentValidation;
using LanguageExt;
using MediatR;
using static LanguageExt.Prelude;
namespace Application.Commands;

public sealed record CreateVehicleCategory(string Name) : IRequest<Either<VehicleCategoryError,VehicleCategory>>;
public sealed class CreateVehicleCategoryValidator : AbstractValidator<CreateVehicleCategory>
{
    public CreateVehicleCategoryValidator() { RuleFor(x => x.Name).NotEmpty().MaximumLength(255); }
}
public sealed class CreateVehicleCategoryHandler(IVehicleCategoryRepository categories, IUnitOfWork unit)
    : IRequestHandler<CreateVehicleCategory,Either<VehicleCategoryError,VehicleCategory>>
{
    public async Task<Either<VehicleCategoryError,VehicleCategory>> Handle(CreateVehicleCategory request, CancellationToken ct)
    {
        try
        {
            Either<VehicleCategoryError,VehicleCategory> candidate = await categories.NameExistsAsync(request.Name, ct)
                ? Left<VehicleCategoryError,VehicleCategory>(new VehicleCategoryError.AlreadyExists(request.Name))
                : Right<VehicleCategoryError,VehicleCategory>(VehicleCategory.New(request.Name));
            return await candidate.Match(async category => {
                categories.Add(category); await unit.SaveChangesAsync(ct);
                return Right<VehicleCategoryError,VehicleCategory>(category);
            }, error => Task.FromResult(Left<VehicleCategoryError,VehicleCategory>(error)));
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw; }
        catch (DuplicateValueException ex) when (ex.Constraint == "ix_vehicle_categories_name")
        { return new VehicleCategoryError.AlreadyExists(request.Name); }
        catch (Exception ex) { return new VehicleCategoryError.Unhandled(ex); }
    }
}
