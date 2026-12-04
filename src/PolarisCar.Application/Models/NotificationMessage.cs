namespace PolarisCar.Application.Models;

/// <summary>
/// Represents a rendered notification message.
/// </summary>
public sealed record NotificationMessage(
    string To,
    string Subject,
    string HtmlBody,
    IReadOnlyCollection<NotificationAttachment> Attachments);
