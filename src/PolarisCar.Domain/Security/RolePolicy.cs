using PolarisCar.Domain.Enums;

namespace PolarisCar.Domain.Security;

/// <summary>
/// Provides helper methods for role hierarchy and access checks.
/// </summary>
public static class RolePolicy
{
    /// <summary>
    /// Determines whether a role satisfies the requested role context.
    /// </summary>
    /// <param name="assignedRoles">The roles assigned to the signed-in user.</param>
    /// <param name="requestedRole">The role context requested by the client.</param>
    /// <returns><c>true</c> when the user may operate in the requested context; otherwise, <c>false</c>.</returns>
    public static bool CanOperateAs(IReadOnlyCollection<ApplicationRole> assignedRoles, ApplicationRole requestedRole)
    {
        ArgumentNullException.ThrowIfNull(assignedRoles);
        return assignedRoles.Any(role => GetRank(role) >= GetRank(requestedRole));
    }

    /// <summary>
    /// Returns the roles available to the UI switcher for the current user.
    /// </summary>
    /// <param name="assignedRoles">The roles assigned to the current user.</param>
    /// <returns>A sorted list of supported role contexts.</returns>
    public static IReadOnlyCollection<ApplicationRole> GetAvailableContexts(IReadOnlyCollection<ApplicationRole> assignedRoles)
    {
        ArgumentNullException.ThrowIfNull(assignedRoles);

        var contexts = new HashSet<ApplicationRole>();
        if (assignedRoles.Any(role => GetRank(role) >= GetRank(ApplicationRole.Initiator)))
        {
            contexts.Add(ApplicationRole.Initiator);
        }

        if (assignedRoles.Any(role => GetRank(role) >= GetRank(ApplicationRole.Owner)))
        {
            contexts.Add(ApplicationRole.Owner);
        }

        if (assignedRoles.Any(role => GetRank(role) >= GetRank(ApplicationRole.Approver)))
        {
            contexts.Add(ApplicationRole.Approver);
        }

        return contexts.OrderBy(GetRank).ToArray();
    }

    private static int GetRank(ApplicationRole role)
    {
        return role switch
        {
            ApplicationRole.Initiator => 1,
            ApplicationRole.Owner => 2,
            ApplicationRole.Approver => 3,
            _ => 0,
        };
    }
}
