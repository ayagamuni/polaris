using System.ComponentModel.DataAnnotations;
using PolarisCar.Domain.Enums;

namespace PolarisCar.Application.Dtos.WorkOrders;

/// <summary>
/// Represents the payload used to update a work order.
/// </summary>
public sealed class UpdateWorkOrderRequest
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
    /// Gets or sets the optional line.
    /// </summary>
    [MaxLength(100)]
    public string? Line { get; set; }

    /// <summary>
    /// Gets or sets the optional part number.
    /// </summary>
    [MaxLength(100)]
    public string? PartNumber { get; set; }

    /// <summary>
    /// Gets or sets the optional owner identifier.
    /// </summary>
    public Guid? OwnerId { get; set; }

    /// <summary>
    /// Gets or sets the optional approver identifier.
    /// </summary>
    public Guid? ApproverId { get; set; }

    /// <summary>
    /// Gets or sets the optional due date.
    /// </summary>
    public DateOnly? DueDate { get; set; }

    /// <summary>
    /// Gets or sets the optional containment action.
    /// </summary>
    [MaxLength(4000)]
    public string? ContainmentAction { get; set; }

    /// <summary>
    /// Gets or sets the optional root cause.
    /// </summary>
    [MaxLength(4000)]
    public string? RootCause { get; set; }

    /// <summary>
    /// Gets or sets the optional corrective action plan.
    /// </summary>
    [MaxLength(4000)]
    public string? CorrectiveActionPlan { get; set; }

    /// <summary>
    /// Gets or sets the optional verification notes.
    /// </summary>
    [MaxLength(4000)]
    public string? VerificationNotes { get; set; }

    /// <summary>
    /// Gets or sets the concurrency token.
    /// </summary>
    [Required]
    public string ConcurrencyToken { get; set; } = string.Empty;
}
