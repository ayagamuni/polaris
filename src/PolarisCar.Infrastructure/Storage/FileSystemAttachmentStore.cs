using PolarisCar.Application.Contracts;
using PolarisCar.Application.Options;
using Microsoft.Extensions.Options;

namespace PolarisCar.Infrastructure.Storage;

/// <summary>
/// File-system attachment storage implementation.
/// </summary>
public sealed class FileSystemAttachmentStore : IAttachmentStore
{
    private readonly string _rootPath;

    /// <summary>
    /// Initializes a new instance of the <see cref="FileSystemAttachmentStore"/> class.
    /// </summary>
    public FileSystemAttachmentStore(IOptions<AttachmentOptions> options)
    {
        _rootPath = Path.GetFullPath(options.Value.RootPath);
        Directory.CreateDirectory(_rootPath);
    }

    /// <inheritdoc />
    public async Task SaveAsync(string storedName, Stream content, CancellationToken cancellationToken)
    {
        var path = GetPath(storedName);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        await using var fileStream = File.Create(path);
        content.Position = 0;
        await content.CopyToAsync(fileStream, cancellationToken);
    }

    /// <inheritdoc />
    public Task<Stream> OpenReadAsync(string storedName, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Stream stream = File.OpenRead(GetPath(storedName));
        return Task.FromResult(stream);
    }

    /// <inheritdoc />
    public Task DeleteAsync(string storedName, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var path = GetPath(storedName);
        if (File.Exists(path))
        {
            File.Delete(path);
        }

        return Task.CompletedTask;
    }

    private string GetPath(string storedName)
    {
        return Path.Combine(_rootPath, storedName);
    }
}
