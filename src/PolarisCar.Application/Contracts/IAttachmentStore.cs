namespace PolarisCar.Application.Contracts;

/// <summary>
/// Provides private attachment storage operations.
/// </summary>
public interface IAttachmentStore
{
    /// <summary>
    /// Saves an attachment stream.
    /// </summary>
    /// <param name="storedName">The generated storage name.</param>
    /// <param name="content">The attachment content stream.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    Task SaveAsync(string storedName, Stream content, CancellationToken cancellationToken);

    /// <summary>
    /// Opens an attachment stream for download.
    /// </summary>
    /// <param name="storedName">The generated storage name.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The readable content stream.</returns>
    Task<Stream> OpenReadAsync(string storedName, CancellationToken cancellationToken);

    /// <summary>
    /// Deletes a stored attachment.
    /// </summary>
    /// <param name="storedName">The generated storage name.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    Task DeleteAsync(string storedName, CancellationToken cancellationToken);
}
