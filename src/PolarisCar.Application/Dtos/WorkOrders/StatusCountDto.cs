using PolarisCar.Domain.Enums;

namespace PolarisCar.Application.Dtos.WorkOrders;

/// <summary>
/// Represents a count grouped by work order status.
/// </summary>
public sealed class StatusCountDto
{
    /// <summary>
    /// Gets or sets the status.
    /// </summary>
    public WorkOrderStatus Status { get; set; }

    /// <summary>
    /// Gets or sets the count.
    /// </summary>
    public int Count { get; set; }
}
