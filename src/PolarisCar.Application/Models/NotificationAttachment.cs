namespace PolarisCar.Application.Models;

/// <summary>
/// Represents an attachment included with a notification.
/// </summary>
public sealed record NotificationAttachment(string FileName, string ContentType, string StoredName);