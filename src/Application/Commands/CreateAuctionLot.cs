using Application.Abstractions;
using Application.Errors;
using Domain.AuctionLots;
using Domain.VehicleCategories;
using FluentValidation;
using LanguageExt;
using MediatR;
using static LanguageExt.Prelude;
namespace Application.Commands;

public sealed record CreateAuctionLot(LotDetails Details) : IRequest<Either<AuctionLotError,AuctionLot>>;
public sealed class CreateAuctionLotValidator : AbstractValidator<CreateAuctionLot>
{
    public CreateAuctionLotValidator() { RuleFor(x => x.Details).NotNull().SetValidator(new LotDetailsValidator()); }
}
public sealed class CreateAuctionLotHandler(IAuctionLotRepository lots, IVehicleCategoryRepository categories,
    IUnitOfWork unit, IEmailSendingService notifications) : IRequestHandler<CreateAuctionLot,Either<AuctionLotError,AuctionLot>>
{
    public async Task<Either<AuctionLotError,AuctionLot>> Handle(CreateAuctionLot request, CancellationToken ct)
    {
        try
        {
            var checkedDetails = await LotChecks.ValidateReferences(request.Details, None, lots, categories, ct);
            return await checkedDetails.Match(async details => {
                var lot = AuctionLot.New(details.Title, details.Description, details.Attributes, details.StartingPrice);
                lot.SyncCategories(details.CategoryIds.Select(id => new VehicleCategoryId(id)));
                lots.Add(lot);
                await unit.SaveChangesAsync(ct);
                await notifications.SendLotCreatedAsync(lot.Id, ct);
                return Right<AuctionLotError,AuctionLot>(lot);
            }, error => Task.FromResult(Left<AuctionLotError,AuctionLot>(error)));
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw; }
        catch (DuplicateValueException ex) when (ex.Constraint == "ix_auction_lots_title")
        { return new AuctionLotError.AlreadyExists(request.Details.Title); }
        catch (Exception ex) { return new AuctionLotError.Unhandled(ex); }
    }
}
