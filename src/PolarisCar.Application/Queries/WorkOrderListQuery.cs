using PolarisCar.Application.Models;
using PolarisCar.Domain.Enums;

namespace PolarisCar.Application.Queries;

/// <summary>
/// Represents filters for listing work orders.
/// </summary>
public sealed record WorkOrderListQuery(
    ActorContext Actor,
    WorkOrderStatus? Status,
    WorkOrderSeverity? Severity,
    string? Plant,
    bool? Overdue,
    string? Search,
    int PageNumber,
    int PageSize,
    bool IncludeDeleted = false);
