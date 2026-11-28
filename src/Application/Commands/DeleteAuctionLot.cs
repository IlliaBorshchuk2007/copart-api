using Application.Abstractions;
using Application.Errors;
using Domain.AuctionLots;
using Domain.VehicleCategories;
using FluentValidation;
using LanguageExt;
using MediatR;
using Unit = LanguageExt.Unit;
using static LanguageExt.Prelude;
namespace Application.Commands;

public sealed record DeleteAuctionLot(Guid Id) : IRequest<Either<AuctionLotError,Unit>>;
public sealed class DeleteAuctionLotValidator : AbstractValidator<DeleteAuctionLot>
{
    public DeleteAuctionLotValidator() { RuleFor(x => x.Id).NotEmpty(); }
}
public sealed class DeleteAuctionLotHandler(IAuctionLotRepository lots, IUnitOfWork unit)
    : IRequestHandler<DeleteAuctionLot,Either<AuctionLotError,Unit>>
{
    public async Task<Either<AuctionLotError,Unit>> Handle(DeleteAuctionLot request, CancellationToken ct)
    {
        try
        {
            var id = new AuctionLotId(request.Id);
            return await (await lots.FindAsync(id, ct)).Match(async lot => {
                lots.Remove(lot); await unit.SaveChangesAsync(ct); return Right<AuctionLotError,Unit>(Unit.Default);
            }, () => Task.FromResult(Left<AuctionLotError,Unit>(new AuctionLotError.NotFound(id))));
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw; }
        catch (Exception ex) { return new AuctionLotError.Unhandled(ex); }
    }
}
