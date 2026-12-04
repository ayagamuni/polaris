namespace PolarisCar.Domain.Entities;

/// <summary>
/// Represents a queued e-mail notification for asynchronous delivery.
/// </summary>
public sealed class NotificationOutboxMessage
{
    /// <summary>
    /// Gets or sets the message identifier.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Gets or sets the related work order identifier.
    /// </summary>
    public Guid WorkOrderId { get; set; }

    /// <summary>
    /// Gets or sets the event type name.
    /// </summary>
    public string EventType { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the notification channel.
    /// </summary>
    public string Channel { get; set; } = "Email";

    /// <summary>
    /// Gets or sets the recipient address.
    /// </summary>
    public string Recipient { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the recipient user identifier.
    /// </summary>
    public Guid RecipientUserId { get; set; }

    /// <summary>
    /// Gets or sets the payload JSON.
    /// </summary>
    public string PayloadJson { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the unique deduplication key.
    /// </summary>
    public string DedupKey { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the UTC creation timestamp.
    /// </summary>
    public DateTimeOffset CreatedAtUtc { get; set; }

    /// <summary>
    /// Gets or sets the retry count.
    /// </summary>
    public int Attempts { get; set; }

    /// <summary>
    /// Gets or sets the next UTC retry timestamp.
    /// </summary>
    public DateTimeOffset NextAttemptAtUtc { get; set; }

    /// <summary>
    /// Gets or sets the UTC sent timestamp.
    /// </summary>
    public DateTimeOffset? SentAtUtc { get; set; }

    /// <summary>
    /// Gets or sets the last delivery error.
    /// </summary>
    public string? LastError { get; set; }
}
