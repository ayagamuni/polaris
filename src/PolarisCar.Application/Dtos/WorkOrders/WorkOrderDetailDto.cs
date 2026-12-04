using PolarisCar.Domain.Enums;

namespace PolarisCar.Application.Dtos.WorkOrders;

/// <summary>
/// Represents a full work order payload for the detail page.
/// </summary>
public sealed class WorkOrderDetailDto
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
    /// Gets or sets the current status.
    /// </summary>
    public WorkOrderStatus Status { get; set; }

    /// <summary>
    /// Gets or sets the title.
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the description.
    /// </summary>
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
    public string Plant { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the optional line.
    /// </summary>
    public string? Line { get; set; }

    /// <summary>
    /// Gets or sets the optional part number.
    /// </summary>
    public string? PartNumber { get; set; }

    /// <summary>
    /// Gets or sets the due date.
    /// </summary>
    public DateOnly? DueDate { get; set; }

    /// <summary>
    /// Gets or sets the containment action.
    /// </summary>
    public string? ContainmentAction { get; set; }

    /// <summary>
    /// Gets or sets the root cause.
    /// </summary>
    public string? RootCause { get; set; }

    /// <summary>
    /// Gets or sets the corrective action plan.
    /// </summary>
    public string? CorrectiveActionPlan { get; set; }

    /// <summary>
    /// Gets or sets the verification notes.
    /// </summary>
    public string? VerificationNotes { get; set; }

    /// <summary>
    /// Gets or sets the initiator summary.
    /// </summary>
    public Common.UserSummaryDto Initiator { get; set; } = new();

    /// <summary>
    /// Gets or sets the owner summary.
    /// </summary>
    public Common.UserSummaryDto? Owner { get; set; }

    /// <summary>
    /// Gets or sets the approver summary.
    /// </summary>
    public Common.UserSummaryDto? Approver { get; set; }

    /// <summary>
    /// Gets or sets the allowed UI actions.
    /// </summary>
    public IReadOnlyCollection<AllowedActionDto> AllowedActions { get; set; } = Array.Empty<AllowedActionDto>();

    /// <summary>
    /// Gets or sets the attachment metadata.
    /// </summary>
    public IReadOnlyCollection<AttachmentDto> Attachments { get; set; } = Array.Empty<AttachmentDto>();

    /// <summary>
    /// Gets or sets the history timeline.
    /// </summary>
    public IReadOnlyCollection<HistoryEntryDto> History { get; set; } = Array.Empty<HistoryEntryDto>();

    /// <summary>
    /// Gets or sets the concurrency token.
    /// </summary>
    public string ConcurrencyToken { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets whether the current user may add attachments.
    /// </summary>
    public bool CanAddAttachment { get; set; }
}
