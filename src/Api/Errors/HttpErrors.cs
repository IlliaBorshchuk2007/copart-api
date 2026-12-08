using Application.Errors;
using Microsoft.AspNetCore.Mvc;
namespace Api.Errors;
public static class HttpErrors
{
    public static IActionResult ToHttp(this VehicleCategoryError error, ILogger logger) => error switch
    {
        VehicleCategoryError.AlreadyExists => Problem(409,"Category name already exists."),
        VehicleCategoryError.NotFound => Problem(404,"Vehicle category not found."),
        VehicleCategoryError.Unhandled failure => Unhandled(failure.Exception,logger),
        _ => Problem(500,"Unexpected error.")
    };
    public static IActionResult ToHttp(this AuctionLotError error, ILogger logger) => error switch
    {
        AuctionLotError.AlreadyExists => Problem(409,"Lot title already exists."),
        AuctionLotError.NotFound => Problem(404,"Auction lot not found."),
        AuctionLotError.GroupsNotFound missing => MissingGroups(missing),
        AuctionLotError.AuctionClosed => Problem(409,"Auction is closed."),
        AuctionLotError.BidTooLow low => Problem(409,$"Bid must be greater than {low.CurrentPrice}.") ,
        AuctionLotError.Unhandled failure => Unhandled(failure.Exception,logger),
        _ => Problem(500,"Unexpected error.")
    };
    private static IActionResult MissingGroups(AuctionLotError.GroupsNotFound error)
    {
        var problem = new ProblemDetails { Status=404, Title="Vehicle categories not found." };
        problem.Extensions["missingCategoryIds"] = error.MissingIds.Select(x => x.Value).ToArray();
        return new ObjectResult(problem) { StatusCode=404 };
    }
    private static IActionResult Unhandled(Exception exception, ILogger logger)
    { logger.LogError(exception,"Unhandled application error"); return Problem(500,"An unexpected error occurred."); }
    private static IActionResult Problem(int status, string title) => new ObjectResult(new ProblemDetails { Status=status, Title=title }) { StatusCode=status };
}
