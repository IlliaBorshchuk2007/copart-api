namespace Application.Errors;
public abstract record AuctionLotError
{
    public sealed record AlreadyExists(string Title) : AuctionLotError;
    public sealed record NotFound(Domain.AuctionLots.AuctionLotId Id) : AuctionLotError;
    public sealed record GroupsNotFound(IReadOnlyCollection<Domain.VehicleCategories.VehicleCategoryId> MissingIds) : AuctionLotError;
    public sealed record AuctionClosed : AuctionLotError;
    public sealed record BidTooLow(decimal CurrentPrice) : AuctionLotError;
    public sealed record Unhandled(Exception Exception) : AuctionLotError;
}
