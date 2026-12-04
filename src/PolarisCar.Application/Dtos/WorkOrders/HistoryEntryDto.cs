using PolarisCar.Domain.Enums;

namespace PolarisCar.Application.Dtos.WorkOrders;

/// <summary>
/// Represents a work order audit timeline entry.
/// </summary>
public sealed class HistoryEntryDto
{
    /// <summary>
    /// Gets or sets the history identifier.
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// Gets or sets the UTC timestamp.
    /// </summary>
    public DateTimeOffset TimestampUtc { get; set; }

    /// <summary>
    /// Gets or sets the actor display name.
    /// </summary>
    public string UserName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the acting role.
    /// </summary>
    public ApplicationRole? ActorRole { get; set; }

    /// <summary>
    /// Gets or sets the action description.
    /// </summary>
    public string Action { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the previous status.
    /// </summary>
    public string? FromStatus { get; set; }

    /// <summary>
    /// Gets or sets the new status.
    /// </summary>
    public string? ToStatus { get; set; }

    /// <summary>
    /// Gets or sets the changed field.
    /// </summary>
    public string? Field { get; set; }

    /// <summary>
    /// Gets or sets the previous value.
    /// </summary>
    public string? OldValue { get; set; }

    /// <summary>
    /// Gets or sets the new value.
    /// </summary>
    public string? NewValue { get; set; }

    /// <summary>
    /// Gets or sets the audit comment.
    /// </summary>
    public string? Comment { get; set; }
}
