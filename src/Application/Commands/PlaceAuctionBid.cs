using Application.Abstractions;
using Application.Errors;
using Domain.AuctionLots;
using FluentValidation;
using LanguageExt;
using MediatR;
using static LanguageExt.Prelude;

namespace Application.Commands;

public sealed record PlaceAuctionBid(Guid LotId, string BidderName, decimal Amount) : IRequest<Either<AuctionLotError, AuctionBid>>;

public sealed class PlaceAuctionBidValidator : AbstractValidator<PlaceAuctionBid>
{
    public PlaceAuctionBidValidator()
    {
        RuleFor(x => x.LotId).NotEmpty();
        RuleFor(x => x.BidderName).NotEmpty().MaximumLength(80);
        RuleFor(x => x.Amount).GreaterThan(0);
    }
}

public sealed class PlaceAuctionBidHandler(IAuctionLotRepository lots, IUnitOfWork unit)
    : IRequestHandler<PlaceAuctionBid, Either<AuctionLotError, AuctionBid>>
{
    public async Task<Either<AuctionLotError, AuctionBid>> Handle(PlaceAuctionBid request, CancellationToken ct)
    {
        var lotId = new AuctionLotId(request.LotId);
        return await (await lots.FindAsync(lotId, ct)).Match(async lot =>
        {
            if (lot.Status != AuctionStatus.Active) return Left<AuctionLotError, AuctionBid>(new AuctionLotError.AuctionClosed());
            if (request.Amount <= lot.CurrentPrice) return Left<AuctionLotError, AuctionBid>(new AuctionLotError.BidTooLow(lot.CurrentPrice));
            var bid = lot.PlaceBid(request.BidderName.Trim(), request.Amount);
            await unit.SaveChangesAsync(ct);
            return Right<AuctionLotError, AuctionBid>(bid);
        }, () => Task.FromResult(Left<AuctionLotError, AuctionBid>(new AuctionLotError.NotFound(lotId))));
    }
}
