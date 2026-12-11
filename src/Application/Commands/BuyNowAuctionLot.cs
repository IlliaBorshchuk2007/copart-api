using Application.Abstractions;
using Application.Errors;
using Domain.AuctionLots;
using FluentValidation;
using LanguageExt;
using MediatR;
using static LanguageExt.Prelude;

namespace Application.Commands;

public sealed record BuyNowAuctionLot(Guid LotId, string BuyerName, decimal Amount) : IRequest<Either<AuctionLotError, AuctionBid>>;
public sealed class BuyNowAuctionLotValidator : AbstractValidator<BuyNowAuctionLot>
{
    public BuyNowAuctionLotValidator() { RuleFor(x => x.LotId).NotEmpty(); RuleFor(x => x.BuyerName).NotEmpty().MaximumLength(80); RuleFor(x => x.Amount).GreaterThan(0); }
}
public sealed class BuyNowAuctionLotHandler(IAuctionLotRepository lots, IUnitOfWork unit)
    : IRequestHandler<BuyNowAuctionLot, Either<AuctionLotError, AuctionBid>>
{
    public async Task<Either<AuctionLotError, AuctionBid>> Handle(BuyNowAuctionLot request, CancellationToken ct)
    {
        var id = new AuctionLotId(request.LotId);
        return await (await lots.FindAsync(id, ct)).MatchAsync(async lot =>
        {
            if (lot.Status != AuctionStatus.Active) return Left<AuctionLotError, AuctionBid>(new AuctionLotError.AuctionClosed());
            if (request.Amount <= lot.CurrentPrice) return Left<AuctionLotError, AuctionBid>(new AuctionLotError.BidTooLow(lot.CurrentPrice));
            var bid = lot.BuyNow(request.BuyerName, request.Amount);
            await unit.SaveChangesAsync(ct);
            return Right<AuctionLotError, AuctionBid>(bid);
        }, () => Task.FromResult(Left<AuctionLotError, AuctionBid>(new AuctionLotError.NotFound(id))));
    }
}
