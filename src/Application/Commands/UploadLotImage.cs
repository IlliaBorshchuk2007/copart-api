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

public sealed record UploadLotImage(Guid Id, string OriginalName, Stream Content, long Length)
    : IRequest<Either<AuctionLotError,LotImage>>;
public sealed class UploadLotImageValidator : AbstractValidator<UploadLotImage>
{
    public UploadLotImageValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.OriginalName).NotEmpty().MaximumLength(255)
            .Must(name => name == Path.GetFileName(name) && !name.Contains('\\'))
            .When(x => !string.IsNullOrEmpty(x.OriginalName), ApplyConditionTo.CurrentValidator);
        RuleFor(x => x.Content).NotNull();
        RuleFor(x => x.Length).GreaterThan(0).LessThanOrEqualTo(10 * 1024 * 1024);
        RuleFor(x => x.OriginalName).Must(name => new[] { ".jpg", ".jpeg", ".png", ".webp", ".gif" }
            .Contains(Path.GetExtension(name).ToLowerInvariant())).When(x => !string.IsNullOrEmpty(x.OriginalName))
            .WithMessage("Supported image extensions: jpg, jpeg, png, webp, gif.");
    }
}
public sealed class UploadLotImageHandler(IAuctionLotRepository lots, IUnitOfWork unit, IFileStorage storage)
    : IRequestHandler<UploadLotImage,Either<AuctionLotError,LotImage>>
{
    public async Task<Either<AuctionLotError,LotImage>> Handle(UploadLotImage request, CancellationToken ct)
    {
        try
        {
            var id = new AuctionLotId(request.Id);
            return await (await lots.FindAsync(id, ct)).Match(async lot => {
                await using var transaction = await unit.BeginTransactionAsync(ct);
                try
                {
                    var image = lot.AddImage(request.OriginalName);
                    await unit.SaveChangesAsync(ct);
                    var path = $"{id.Value}/{image.Id.Value}{Path.GetExtension(image.OriginalName).ToLowerInvariant()}";
                    await storage.StoreAsync(path, request.Content, ct);
                    await transaction.CommitAsync(ct);
                    return Right<AuctionLotError,LotImage>(image);
                }
                catch { await transaction.RollbackAsync(CancellationToken.None); throw; }
            }, () => Task.FromResult(Left<AuctionLotError,LotImage>(new AuctionLotError.NotFound(id))));
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw; }
        catch (Exception ex) { return new AuctionLotError.Unhandled(ex); }
    }
}
