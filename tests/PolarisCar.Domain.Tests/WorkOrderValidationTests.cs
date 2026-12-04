using PolarisCar.Domain.Entities;
using PolarisCar.Domain.Enums;
using PolarisCar.Domain.Exceptions;

namespace PolarisCar.Domain.Tests;

/// <summary>
/// Verifies work-order entity validation rules.
/// </summary>
public sealed class WorkOrderValidationTests
{
    /// <summary>
    /// Ensures opening requires an assigned owner.
    /// </summary>
    [Fact]
    public void ValidateForOpen_Throws_WhenOwnerIsMissing()
    {
        var workOrder = CreateValidWorkOrder();
        workOrder.OwnerId = null;

        var exception = Assert.Throws<DomainException>(() => workOrder.ValidateForOpen());

        Assert.Equal("An owner must be assigned before opening the work order.", exception.Message);
    }

    /// <summary>
    /// Ensures core field validation rejects overlong verification notes.
    /// </summary>
    [Fact]
    public void ValidateCoreFields_Throws_WhenVerificationNotesTooLong()
    {
        var workOrder = CreateValidWorkOrder();
        workOrder.VerificationNotes = new string('a', 4001);

        var exception = Assert.Throws<DomainException>(() => workOrder.ValidateCoreFields());

        Assert.Equal("Verification notes must not exceed 4000 characters.", exception.Message);
    }

    /// <summary>
    /// Ensures valid open-ready work orders pass validation.
    /// </summary>
    [Fact]
    public void ValidateForOpen_DoesNotThrow_ForValidWorkOrder()
    {
        var workOrder = CreateValidWorkOrder();

        var exception = Record.Exception(() => workOrder.ValidateForOpen());

        Assert.Null(exception);
    }

    private static WorkOrder CreateValidWorkOrder()
    {
        return new WorkOrder
        {
            Id = Guid.NewGuid(),
            Number = "CAR-2026-0002",
            Title = "Door fit issue",
            Description = "Door fit issue details",
            Source = WorkOrderSource.CustomerComplaint,
            Severity = WorkOrderSeverity.Medium,
            Plant = "Plant B",
            InitiatorId = Guid.NewGuid(),
            OwnerId = Guid.NewGuid(),
            ApproverId = Guid.NewGuid(),
            DueDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(3)),
            Status = WorkOrderStatus.Draft,
            CreatedAtUtc = DateTimeOffset.UtcNow,
            UpdatedAtUtc = DateTimeOffset.UtcNow,
        };
    }
}
