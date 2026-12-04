namespace PolarisCar.Application.Dtos.WorkOrders;

/// <summary>
/// Represents attachment metadata exposed to clients.
/// </summary>
public sealed class AttachmentDto
{
    /// <summary>
    /// Gets or sets the attachment identifier.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Gets or sets the display name.
    /// </summary>
    public string FileName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the content type.
    /// </summary>
    public string ContentType { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the file size in bytes.
    /// </summary>
    public long SizeBytes { get; set; }

    /// <summary>
    /// Gets or sets the display name of the uploader.
    /// </summary>
    public string UploadedBy { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the UTC upload timestamp.
    /// </summary>
    public DateTimeOffset UploadedAtUtc { get; set; }

    /// <summary>
    /// Gets or sets whether the current user may delete the attachment.
    /// </summary>
    public bool CanDelete { get; set; }
}
