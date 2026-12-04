namespace PolarisCar.Domain.Entities;

/// <summary>
/// Represents a file attached to a work order.
/// </summary>
public sealed class WorkOrderAttachment
{
    /// <summary>
    /// Gets or sets the attachment identifier.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Gets or sets the owning work order identifier.
    /// </summary>
    public Guid WorkOrderId { get; set; }

    /// <summary>
    /// Gets or sets the display file name.
    /// </summary>
    public string FileName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the content type recorded for the file.
    /// </summary>
    public string ContentType { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the size of the file in bytes.
    /// </summary>
    public long SizeBytes { get; set; }

    /// <summary>
    /// Gets or sets the generated storage name.
    /// </summary>
    public string StoredName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the SHA-256 digest of the file.
    /// </summary>
    public string Sha256 { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the uploading user identifier.
    /// </summary>
    public Guid UploadedById { get; set; }

    /// <summary>
    /// Gets or sets the UTC upload timestamp.
    /// </summary>
    public DateTimeOffset UploadedAtUtc { get; set; }

    /// <summary>
    /// Gets or sets the deleting user identifier.
    /// </summary>
    public Guid? DeletedById { get; set; }

    /// <summary>
    /// Gets or sets the UTC delete timestamp.
    /// </summary>
    public DateTimeOffset? DeletedAtUtc { get; set; }

    /// <summary>
    /// Gets a value indicating whether the attachment is soft deleted.
    /// </summary>
    public bool IsDeleted => DeletedAtUtc.HasValue;
}
