using PolarisCar.Domain.Enums;
using PolarisCar.Domain.Exceptions;

namespace PolarisCar.Domain.Entities;

/// <summary>
/// Represents a corrective action work order and its domain rules.
/// </summary>
public sealed class WorkOrder
{
    /// <summary>
    /// Gets or sets the work order identifier.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Gets or sets the business work order number.
    /// </summary>
    public string Number { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the title of the work order.
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the detailed problem description.
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the source of the work order.
    /// </summary>
    public WorkOrderSource Source { get; set; }

    /// <summary>
    /// Gets or sets the severity of the work order.
    /// </summary>
    public WorkOrderSeverity Severity { get; set; }

    /// <summary>
    /// Gets or sets the plant name.
    /// </summary>
    public string Plant { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the line name.
    /// </summary>
    public string? Line { get; set; }

    /// <summary>
    /// Gets or sets the part number.
    /// </summary>
    public string? PartNumber { get; set; }

    /// <summary>
    /// Gets or sets the initiator identifier.
    /// </summary>
    public Guid InitiatorId { get; set; }

    /// <summary>
    /// Gets or sets the owner identifier.
    /// </summary>
    public Guid? OwnerId { get; set; }

    /// <summary>
    /// Gets or sets the approver identifier.
    /// </summary>
    public Guid? ApproverId { get; set; }

    /// <summary>
    /// Gets or sets the due date.
    /// </summary>
    public DateOnly? DueDate { get; set; }

    /// <summary>
    /// Gets or sets the containment action text.
    /// </summary>
    public string? ContainmentAction { get; set; }

    /// <summary>
    /// Gets or sets the root cause text.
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
    /// Gets or sets the current status.
    /// </summary>
    public WorkOrderStatus Status { get; set; } = WorkOrderStatus.Draft;

    /// <summary>
    /// Gets or sets the UTC creation timestamp.
    /// </summary>
    public DateTimeOffset CreatedAtUtc { get; set; }

    /// <summary>
    /// Gets or sets the UTC last update timestamp.
    /// </summary>
    public DateTimeOffset UpdatedAtUtc { get; set; }

    /// <summary>
    /// Gets or sets the UTC close timestamp.
    /// </summary>
    public DateTimeOffset? ClosedAtUtc { get; set; }

    /// <summary>
    /// Gets or sets the soft delete flag.
    /// </summary>
    public bool IsDeleted { get; set; }

    /// <summary>
    /// Gets or sets the UTC delete timestamp.
    /// </summary>
    public DateTimeOffset? DeletedAtUtc { get; set; }

    /// <summary>
    /// Gets or sets the deleting user identifier.
    /// </summary>
    public Guid? DeletedById { get; set; }

    /// <summary>
    /// Gets or sets the delete reason.
    /// </summary>
    public string? DeleteReason { get; set; }

    /// <summary>
    /// Gets or sets the optimistic concurrency token.
    /// </summary>
    public Guid ConcurrencyToken { get; set; } = Guid.NewGuid();

    /// <summary>
    /// Gets the attachment collection.
    /// </summary>
    public ICollection<WorkOrderAttachment> Attachments { get; } = new List<WorkOrderAttachment>();

    /// <summary>
    /// Gets the immutable audit history collection.
    /// </summary>
    public ICollection<WorkOrderHistory> History { get; } = new List<WorkOrderHistory>();

    /// <summary>
    /// Validates the work order fields required for opening the request.
    /// </summary>
    public void ValidateForOpen()
    {
        ValidateText(Title, 200, "Title is required and must not exceed 200 characters.");
        ValidateText(Description, 4000, "Description is required and must not exceed 4000 characters.");
        ValidateText(Plant, 100, "Plant is required and must not exceed 100 characters.");

        if (OwnerId is null)
        {
            throw new DomainException("An owner must be assigned before opening the work order.");
        }

        if (ApproverId is null)
        {
            throw new DomainException("An approver must be assigned before opening the work order.");
        }

        if (DueDate is null)
        {
            throw new DomainException("A due date must be assigned before opening the work order.");
        }
    }

    /// <summary>
    /// Validates the editable fields on the work order entity.
    /// </summary>
    public void ValidateCoreFields()
    {
        ValidateText(Title, 200, "Title is required and must not exceed 200 characters.");
        ValidateText(Description, 4000, "Description is required and must not exceed 4000 characters.");
        ValidateText(Plant, 100, "Plant is required and must not exceed 100 characters.");

        if (!string.IsNullOrWhiteSpace(Line) && Line.Length > 100)
        {
            throw new DomainException("Line must not exceed 100 characters.");
        }

        if (!string.IsNullOrWhiteSpace(PartNumber) && PartNumber.Length > 100)
        {
            throw new DomainException("Part number must not exceed 100 characters.");
        }

        if (!string.IsNullOrWhiteSpace(ContainmentAction) && ContainmentAction.Length > 4000)
        {
            throw new DomainException("Containment action must not exceed 4000 characters.");
        }

        if (!string.IsNullOrWhiteSpace(RootCause) && RootCause.Length > 4000)
        {
            throw new DomainException("Root cause must not exceed 4000 characters.");
        }

        if (!string.IsNullOrWhiteSpace(CorrectiveActionPlan) && CorrectiveActionPlan.Length > 4000)
        {
            throw new DomainException("Corrective action plan must not exceed 4000 characters.");
        }

        if (!string.IsNullOrWhiteSpace(VerificationNotes) && VerificationNotes.Length > 4000)
        {
            throw new DomainException("Verification notes must not exceed 4000 characters.");
        }
    }

    private static void ValidateText(string? value, int maxLength, string message)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Length > maxLength)
        {
            throw new DomainException(message);
        }
    }
}
