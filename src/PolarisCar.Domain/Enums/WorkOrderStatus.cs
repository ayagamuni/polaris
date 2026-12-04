namespace PolarisCar.Domain.Enums;

/// <summary>
/// Represents the lifecycle states of a corrective action work order.
/// </summary>
public enum WorkOrderStatus
{
    Draft = 1,
    Open = 2,
    Containment = 3,
    RootCauseAnalysis = 4,
    CorrectiveAction = 5,
    Verification = 6,
    Closed = 7,
    Cancelled = 8
}
