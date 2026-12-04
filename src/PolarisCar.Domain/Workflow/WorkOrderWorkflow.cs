using PolarisCar.Domain.Enums;
using PolarisCar.Domain.Exceptions;

namespace PolarisCar.Domain.Workflow;

/// <summary>
/// Encapsulates workflow transition validation for corrective action work orders.
/// </summary>
public static class WorkOrderWorkflow
{
    /// <summary>
    /// Validates whether a transition is allowed for the requested role.
    /// </summary>
    /// <param name="currentStatus">The current work order status.</param>
    /// <param name="targetStatus">The target work order status.</param>
    /// <param name="role">The acting role context.</param>
    /// <param name="comment">The optional transition comment.</param>
    /// <param name="workOrder">The work order to validate.</param>
    public static void EnsureCanTransition(
        WorkOrderStatus currentStatus,
        WorkOrderStatus targetStatus,
        ApplicationRole role,
        string? comment,
        Entities.WorkOrder workOrder)
    {
        ArgumentNullException.ThrowIfNull(workOrder);

        if (currentStatus == WorkOrderStatus.Closed || currentStatus == WorkOrderStatus.Cancelled)
        {
            throw new DomainException("Closed or cancelled work orders cannot be changed.");
        }

        if (currentStatus == WorkOrderStatus.Draft && targetStatus == WorkOrderStatus.Open)
        {
            EnsureInitiatorOrHigher(role);
            workOrder.ValidateForOpen();
            return;
        }

        if (currentStatus == WorkOrderStatus.Open && targetStatus == WorkOrderStatus.Containment)
        {
            EnsureOwnerOrHigher(role);
            return;
        }

        if (currentStatus == WorkOrderStatus.Containment && targetStatus == WorkOrderStatus.RootCauseAnalysis)
        {
            EnsureOwnerOrHigher(role);
            EnsureRequiredText(workOrder.ContainmentAction, "Containment action is required before moving to root cause analysis.");
            return;
        }

        if (currentStatus == WorkOrderStatus.RootCauseAnalysis && targetStatus == WorkOrderStatus.CorrectiveAction)
        {
            EnsureOwnerOrHigher(role);
            EnsureRequiredText(workOrder.RootCause, "Root cause is required before moving to corrective action.");
            return;
        }

        if (currentStatus == WorkOrderStatus.CorrectiveAction && targetStatus == WorkOrderStatus.Verification)
        {
            EnsureOwnerOrHigher(role);
            EnsureRequiredText(workOrder.CorrectiveActionPlan, "Corrective action plan is required before moving to verification.");
            return;
        }

        if (currentStatus == WorkOrderStatus.Verification && targetStatus == WorkOrderStatus.Closed)
        {
            EnsureApprover(role);
            EnsureRequiredText(workOrder.VerificationNotes, "Verification notes are required before closing the work order.");
            return;
        }

        if (currentStatus == WorkOrderStatus.Verification && targetStatus == WorkOrderStatus.CorrectiveAction)
        {
            EnsureApprover(role);
            EnsureRequiredText(comment, "A rejection comment is required when sending the work order back.");
            return;
        }

        if (targetStatus == WorkOrderStatus.Cancelled)
        {
            EnsureApprover(role);
            EnsureRequiredText(comment, "A cancellation comment is required.");
            return;
        }

        throw new DomainException($"The transition from {currentStatus} to {targetStatus} is not allowed.");
    }

    private static void EnsureInitiatorOrHigher(ApplicationRole role)
    {
        if (role is < ApplicationRole.Initiator or > ApplicationRole.Approver)
        {
            throw new DomainException("Only an initiator, owner, or approver can perform this action.");
        }
    }

    private static void EnsureOwnerOrHigher(ApplicationRole role)
    {
        if (role is not (ApplicationRole.Owner or ApplicationRole.Approver))
        {
            throw new DomainException("Only the assigned owner or an approver can perform this action.");
        }
    }

    private static void EnsureApprover(ApplicationRole role)
    {
        if (role != ApplicationRole.Approver)
        {
            throw new DomainException("Only an approver can perform this action.");
        }
    }

    private static void EnsureRequiredText(string? value, string message)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new DomainException(message);
        }
    }
}
