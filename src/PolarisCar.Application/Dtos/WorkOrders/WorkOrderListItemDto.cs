using PolarisCar.Domain.Enums;

namespace PolarisCar.Application.Dtos.WorkOrders;

/// <summary>
/// Represents a work order row shown in list and dashboard views.
/// </summary>
public sealed class WorkOrderListItemDto
{
    /// <summary>
    /// Gets or sets the work order identifier.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Gets or sets the work order number.
    /// </summary>
    public string Number { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the work order title.
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the current status.
    /// </summary>
    public WorkOrderStatus Status { get; set; }

    /// <summary>
    /// Gets or sets the severity.
    /// </summary>
    public WorkOrderSeverity Severity { get; set; }

    /// <summary>
    /// Gets or sets the plant.
    /// </summary>
    public string Plant { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the due date.
    /// </summary>
    public DateOnly? DueDate { get; set; }

    /// <summary>
    /// Gets or sets the owner display name.
    /// </summary>
    public string? OwnerName { get; set; }

    /// <summary>
    /// Gets or sets the approver display name.
    /// </summary>
    public string? ApproverName { get; set; }

    /// <summary>
    /// Gets or sets whether the work order is overdue.
    /// </summary>
    public bool IsOverdue { get; set; }
}
