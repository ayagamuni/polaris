using PolarisCar.Application.Models;

namespace PolarisCar.Infrastructure.Notifications;

/// <summary>
/// Serializable payload stored in the notification outbox.
/// </summary>
public sealed class NotificationOutboxPayload
{
    /// <summary>
    /// Gets or sets the e-mail subject.
    /// </summary>
    public string Subject { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the HTML body.
    /// </summary>
    public string HtmlBody { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the attachment metadata.
    /// </summary>
    public IReadOnlyCollection<NotificationAttachment> Attachments { get; set; } = Array.Empty<NotificationAttachment>();
}
