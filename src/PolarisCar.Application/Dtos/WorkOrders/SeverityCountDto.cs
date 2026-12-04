using PolarisCar.Domain.Enums;

namespace PolarisCar.Application.Dtos.WorkOrders;

/// <summary>
/// Represents a count grouped by work order severity.
/// </summary>
public sealed class SeverityCountDto
{
    /// <summary>
    /// Gets or sets the severity.
    /// </summary>
    public WorkOrderSeverity Severity { get; set; }

    /// <summary>
    /// Gets or sets the count.
    /// </summary>
    public int Count { get; set; }
}
