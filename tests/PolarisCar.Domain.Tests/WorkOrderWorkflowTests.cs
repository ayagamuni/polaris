using PolarisCar.Domain.Entities;
using PolarisCar.Domain.Enums;
using PolarisCar.Domain.Exceptions;
using PolarisCar.Domain.Workflow;

namespace PolarisCar.Domain.Tests;

/// <summary>
/// Verifies workflow transition rules for work orders.
/// </summary>
public sealed class WorkOrderWorkflowTests
{
    /// <summary>
    /// Ensures owner-level users can move open work orders into containment.
    /// </summary>
    [Fact]
    public void EnsureCanTransition_AllowsOwnerToMoveOpenToContainment()
    {
        var workOrder = CreateValidWorkOrder(WorkOrderStatus.Open);

        var exception = Record.Exception(() => WorkOrderWorkflow.EnsureCanTransition(
            WorkOrderStatus.Open,
            WorkOrderStatus.Containment,
            ApplicationRole.Owner,
            null,
            workOrder));

        Assert.Null(exception);
    }

    /// <summary>
    /// Ensures an approver comment is required when sending verification back.
    /// </summary>
    [Fact]
    public void EnsureCanTransition_RequiresComment_WhenSendingBackFromVerification()
    {
        var workOrder = CreateValidWorkOrder(WorkOrderStatus.Verification);

        var exception = Assert.Throws<DomainException>(() => WorkOrderWorkflow.EnsureCanTransition(
            WorkOrderStatus.Verification,
            WorkOrderStatus.CorrectiveAction,
            ApplicationRole.Approver,
            null,
            workOrder));

        Assert.Equal("A rejection comment is required when sending the work order back.", exception.Message);
    }

    /// <summary>
    /// Ensures owners cannot close a work order directly.
    /// </summary>
    [Fact]
    public void EnsureCanTransition_RejectsOwnerClosingWorkOrder()
    {
        var workOrder = CreateValidWorkOrder(WorkOrderStatus.Verification);
        workOrder.VerificationNotes = "Verified.";

        var exception = Assert.Throws<DomainException>(() => WorkOrderWorkflow.EnsureCanTransition(
            WorkOrderStatus.Verification,
            WorkOrderStatus.Closed,
            ApplicationRole.Owner,
            null,
            workOrder));

        Assert.Equal("Only an approver can perform this action.", exception.Message);
    }

    private static WorkOrder CreateValidWorkOrder(WorkOrderStatus status)
    {
        return new WorkOrder
        {
            Id = Guid.NewGuid(),
            Number = "CAR-2026-0001",
            Title = "Brake issue",
            Description = "Brake issue details",
            Source = WorkOrderSource.InternalAudit,
            Severity = WorkOrderSeverity.High,
            Plant = "Plant A",
            InitiatorId = Guid.NewGuid(),
            OwnerId = Guid.NewGuid(),
            ApproverId = Guid.NewGuid(),
            DueDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(7)),
            Status = status,
            ContainmentAction = "Containment complete",
            RootCause = "Root cause found",
            CorrectiveActionPlan = "Corrective action ready",
            VerificationNotes = "Verification completed",
            CreatedAtUtc = DateTimeOffset.UtcNow,
            UpdatedAtUtc = DateTimeOffset.UtcNow,
        };
    }
}
