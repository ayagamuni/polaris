namespace PolarisCar.Domain.Enums;

/// <summary>
/// Represents the origin of a corrective action request.
/// </summary>
public enum WorkOrderSource
{
    InternalAudit = 1,
    CustomerComplaint = 2,
    ProductionNonconformance = 3,
    Supplier = 4
}
