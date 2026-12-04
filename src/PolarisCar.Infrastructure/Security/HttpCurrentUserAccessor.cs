using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Http;
using PolarisCar.Application.Contracts;
using PolarisCar.Application.Models;
using PolarisCar.Domain.Enums;

namespace PolarisCar.Infrastructure.Security;

/// <summary>
/// Reads the authenticated actor from the current HTTP context.
/// </summary>
public sealed class HttpCurrentUserAccessor : ICurrentUserAccessor
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    /// <summary>
    /// Initializes a new instance of the <see cref="HttpCurrentUserAccessor"/> class.
    /// </summary>
    public HttpCurrentUserAccessor(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    /// <inheritdoc />
    public ActorContext GetCurrent()
    {
        var user = _httpContextAccessor.HttpContext?.User ?? throw new InvalidOperationException("No authenticated user context is available.");
        var userId = Guid.Parse(GetRequiredClaim(user, ClaimTypes.NameIdentifier, JwtRegisteredClaimNames.Sub));
        var username = GetRequiredClaim(user, JwtRegisteredClaimNames.UniqueName, ClaimTypes.Name, ClaimTypes.Upn);
        var displayName = user.FindFirstValue(ClaimTypes.GivenName) ?? user.FindFirstValue(ClaimTypes.Name) ?? username;
        var email = user.FindFirstValue(ClaimTypes.Email) ?? string.Empty;
        var activeRole = Enum.Parse<ApplicationRole>(GetRequiredClaim(user, ClaimTypes.Role));
        var assignedRoles = user.FindAll("assigned_role").Select(x => Enum.Parse<ApplicationRole>(x.Value)).Distinct().OrderBy(x => (int)x).ToArray();
        if (assignedRoles.Length == 0)
        {
            assignedRoles = new[] { activeRole };
        }

        return new ActorContext(userId, username, displayName, email, activeRole, assignedRoles);
    }

    private static string GetRequiredClaim(ClaimsPrincipal principal, params string[] claimTypes)
    {
        foreach (var claimType in claimTypes)
        {
            var value = principal.FindFirstValue(claimType);
            if (!string.IsNullOrWhiteSpace(value))
            {
                return value;
            }
        }

        throw new InvalidOperationException($"Missing required claim: {string.Join(", ", claimTypes)}.");
    }
}
