namespace Application.Abstractions;
public interface IFileStorage
{
    Task StoreAsync(string path, Stream content, CancellationToken ct = default);
}
