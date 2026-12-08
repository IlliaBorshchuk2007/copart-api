using Application.Abstractions;
using Application.Errors;
using Domain.AuctionLots;
using Domain.VehicleCategories;
using FluentValidation;
using LanguageExt;
using MediatR;
using static LanguageExt.Prelude;
namespace Application.Commands;

public sealed record LotDetails(string Title, string Description, IReadOnlyCollection<Guid> CategoryIds, VehicleAttributes Attributes, decimal StartingPrice = 1000m);
public sealed class LotDetailsValidator : AbstractValidator<LotDetails>
{
    public LotDetailsValidator()
    {
        RuleFor(x => x.Title).NotEmpty().Length(3,255);
        RuleFor(x => x.Description).NotEmpty().Length(3,500);
        RuleFor(x => x.CategoryIds).NotEmpty();
        RuleFor(x => x.StartingPrice).GreaterThan(0);
        RuleForEach(x => x.CategoryIds).NotEmpty();
        RuleFor(x => x.Attributes).NotNull();
    }
}
internal static class LotChecks
{
    public static async Task<Either<AuctionLotError,LotDetails>> ValidateReferences(
        LotDetails details, Option<AuctionLotId> exceptId, IAuctionLotRepository lots, IVehicleCategoryRepository categories, CancellationToken ct)
    {
        Either<AuctionLotError,LotDetails> unique = await lots.TitleExistsAsync(details.Title, exceptId, ct)
            ? Left<AuctionLotError,LotDetails>(new AuctionLotError.AlreadyExists(details.Title))
            : Right<AuctionLotError,LotDetails>(details);
        return await unique.Match(async value => {
            var missing = await categories.FindMissingIdsAsync(value.CategoryIds.Select(id => new VehicleCategoryId(id)), ct);
            return missing.Count > 0
                ? Left<AuctionLotError,LotDetails>(new AuctionLotError.GroupsNotFound(missing))
                : Right<AuctionLotError,LotDetails>(value);
        }, error => Task.FromResult(Left<AuctionLotError,LotDetails>(error)));
    }
}
