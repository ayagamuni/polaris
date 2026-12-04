using System.ComponentModel.DataAnnotations;
using PolarisCar.Domain.Enums;

namespace PolarisCar.Application.Dtos.WorkOrders;

/// <summary>
/// Represents a workflow transition request.
/// </summary>
public sealed class TransitionWorkOrderRequest
{
    /// <summary>
    /// Gets or sets the target status.
    /// </summary>
    public WorkOrderStatus TargetStatus { get; set; }

    /// <summary>
    /// Gets or sets the optional transition comment.
    /// </summary>
    [MaxLength(4000)]
    public string? Comment { get; set; }

    /// <summary>
    /// Gets or sets the concurrency token.
    /// </summary>
    [Required]
    public string ConcurrencyToken { get; set; } = string.Empty;
}
