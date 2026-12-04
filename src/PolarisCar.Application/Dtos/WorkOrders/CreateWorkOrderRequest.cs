using System.ComponentModel.DataAnnotations;
using PolarisCar.Domain.Enums;

namespace PolarisCar.Application.Dtos.WorkOrders;

/// <summary>
/// Represents the payload used to create a draft work order.
/// </summary>
public sealed class CreateWorkOrderRequest
{
    /// <summary>
    /// Gets or sets the title.
    /// </summary>
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the description.
    /// </summary>
    [Required]
    [MaxLength(4000)]
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the source.
    /// </summary>
    public WorkOrderSource Source { get; set; }

    /// <summary>
    /// Gets or sets the severity.
    /// </summary>
    public WorkOrderSeverity Severity { get; set; }

    /// <summary>
    /// Gets or sets the plant.
    /// </summary>
    [Required]
    [MaxLength(100)]
    public string Plant { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the line.
    /// </summary>
    [MaxLength(100)]
    public string? Line { get; set; }

    /// <summary>
    /// Gets or sets the part number.
    /// </summary>
    [MaxLength(100)]
    public string? PartNumber { get; set; }
}
