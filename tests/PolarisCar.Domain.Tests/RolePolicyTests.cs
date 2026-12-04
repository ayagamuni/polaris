using PolarisCar.Domain.Enums;
using PolarisCar.Domain.Security;

namespace PolarisCar.Domain.Tests;

/// <summary>
/// Verifies role hierarchy and dashboard context rules.
/// </summary>
public sealed class RolePolicyTests
{
    /// <summary>
    /// Ensures a higher ranked role can operate in lower dashboard contexts.
    /// </summary>
    [Fact]
    public void CanOperateAs_ReturnsTrue_ForHigherRoleContext()
    {
        var assignedRoles = new[] { ApplicationRole.Approver };

        var result = RolePolicy.CanOperateAs(assignedRoles, ApplicationRole.Owner);

        Assert.True(result);
    }

    /// <summary>
    /// Ensures a lower ranked role cannot operate in a higher dashboard context.
    /// </summary>
    [Fact]
    public void CanOperateAs_ReturnsFalse_ForUnavailableHigherRole()
    {
        var assignedRoles = new[] { ApplicationRole.Initiator };

        var result = RolePolicy.CanOperateAs(assignedRoles, ApplicationRole.Approver);

        Assert.False(result);
    }

    /// <summary>
    /// Ensures the UI receives all supported contexts in rank order.
    /// </summary>
    [Fact]
    public void GetAvailableContexts_ReturnsInheritedContextsInOrder()
    {
        var assignedRoles = new[] { ApplicationRole.Owner };

        var contexts = RolePolicy.GetAvailableContexts(assignedRoles);

        Assert.Equal(new[] { ApplicationRole.Initiator, ApplicationRole.Owner }, contexts);
    }
}
