using Application.Abstractions;
using Application.Errors;
using Domain.AuctionLots;
using Domain.VehicleCategories;
using FluentValidation;
using LanguageExt;
using MediatR;
using static LanguageExt.Prelude;
namespace Application.Commands;

public sealed record UpdateAuctionLot(Guid Id, LotDetails Details) : IRequest<Either<AuctionLotError,AuctionLot>>;
public sealed class UpdateAuctionLotValidator : AbstractValidator<UpdateAuctionLot>
{
    public UpdateAuctionLotValidator()
    { RuleFor(x => x.Id).NotEmpty(); RuleFor(x => x.Details).NotNull().SetValidator(new LotDetailsValidator()); }
}
public sealed class UpdateAuctionLotHandler(IAuctionLotRepository lots, IVehicleCategoryRepository categories, IUnitOfWork unit)
    : IRequestHandler<UpdateAuctionLot,Either<AuctionLotError,AuctionLot>>
{
    public async Task<Either<AuctionLotError,AuctionLot>> Handle(UpdateAuctionLot request, CancellationToken ct)
    {
        try
        {
            await using var transaction = await unit.BeginTransactionAsync(ct);
            try
            {
                var id = new AuctionLotId(request.Id);
                var result = await (await lots.FindAsync(id, ct)).Match(async lot => {
                    var details = await LotChecks.ValidateReferences(request.Details, Some(id), lots, categories, ct);
                    return await details.Match(async value => {
                        lot.UpdateDetails(value.Title, value.Description, value.Attributes);
                        lot.SyncCategories(value.CategoryIds.Select(x => new VehicleCategoryId(x)));
                        await unit.SaveChangesAsync(ct);
                        return Right<AuctionLotError,AuctionLot>(lot);
                    }, error => Task.FromResult(Left<AuctionLotError,AuctionLot>(error)));
                }, () => Task.FromResult(Left<AuctionLotError,AuctionLot>(new AuctionLotError.NotFound(id))));
                await result.Match(_ => transaction.CommitAsync(ct), _ => transaction.RollbackAsync(CancellationToken.None));
                return result;
            }
            catch { await transaction.RollbackAsync(CancellationToken.None); throw; }
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw; }
        catch (DuplicateValueException ex) when (ex.Constraint == "ix_auction_lots_title")
        { return new AuctionLotError.AlreadyExists(request.Details.Title); }
        catch (Exception ex) { return new AuctionLotError.Unhandled(ex); }
    }
}
