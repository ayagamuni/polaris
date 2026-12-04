using PolarisCar.Domain.Enums;

namespace PolarisCar.Domain.Entities;

/// <summary>
/// Represents an immutable audit history record for a work order.
/// </summary>
public sealed class WorkOrderHistory
{
    /// <summary>
    /// Gets or sets the history identifier.
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// Gets or sets the work order identifier.
    /// </summary>
    public Guid WorkOrderId { get; set; }

    /// <summary>
    /// Gets or sets the UTC timestamp of the audited action.
    /// </summary>
    public DateTimeOffset TimestampUtc { get; set; }

    /// <summary>
    /// Gets or sets the actor identifier.
    /// </summary>
    public Guid? UserId { get; set; }

    /// <summary>
    /// Gets or sets the actor display name.
    /// </summary>
    public string UserName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the acting role for the audit record.
    /// </summary>
    public ApplicationRole? ActorRole { get; set; }

    /// <summary>
    /// Gets or sets the audit action type.
    /// </summary>
    public string Action { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the previous status.
    /// </summary>
    public WorkOrderStatus? FromStatus { get; set; }

    /// <summary>
    /// Gets or sets the new status.
    /// </summary>
    public WorkOrderStatus? ToStatus { get; set; }

    /// <summary>
    /// Gets or sets the changed field name.
    /// </summary>
    public string? Field { get; set; }

    /// <summary>
    /// Gets or sets the old value.
    /// </summary>
    public string? OldValue { get; set; }

    /// <summary>
    /// Gets or sets the new value.
    /// </summary>
    public string? NewValue { get; set; }

    /// <summary>
    /// Gets or sets an optional audit comment.
    /// </summary>
    public string? Comment { get; set; }
}
