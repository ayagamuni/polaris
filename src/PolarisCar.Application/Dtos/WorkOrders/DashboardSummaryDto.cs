using PolarisCar.Domain.Enums;

namespace PolarisCar.Application.Dtos.WorkOrders;

/// <summary>
/// Represents dashboard counts and highlights for a role context.
/// </summary>
public sealed class DashboardSummaryDto
{
    /// <summary>
    /// Gets or sets the current dashboard role context.
    /// </summary>
    public ApplicationRole DashboardRole { get; set; }

    /// <summary>
    /// Gets or sets the available dashboard contexts.
    /// </summary>
    public IReadOnlyCollection<ApplicationRole> AvailableContexts { get; set; } = Array.Empty<ApplicationRole>();

    /// <summary>
    /// Gets or sets the counts grouped by status.
    /// </summary>
    public IReadOnlyCollection<StatusCountDto> StatusCounts { get; set; } = Array.Empty<StatusCountDto>();

    /// <summary>
    /// Gets or sets the counts grouped by severity.
    /// </summary>
    public IReadOnlyCollection<SeverityCountDto> SeverityCounts { get; set; } = Array.Empty<SeverityCountDto>();

    /// <summary>
    /// Gets or sets the overdue count.
    /// </summary>
    public int OverdueCount { get; set; }

    /// <summary>
    /// Gets or sets the recent work orders.
    /// </summary>
    public IReadOnlyCollection<WorkOrderListItemDto> RecentWorkOrders { get; set; } = Array.Empty<WorkOrderListItemDto>();
}
