using PolarisCar.Domain.Enums;

namespace PolarisCar.Application.Models;

/// <summary>
/// Represents the authenticated user context used by the application layer.
/// </summary>
public sealed record ActorContext(
    Guid UserId,
    string UserName,
    string DisplayName,
    string Email,
    ApplicationRole ActiveRole,
    IReadOnlyCollection<ApplicationRole> AssignedRoles);
