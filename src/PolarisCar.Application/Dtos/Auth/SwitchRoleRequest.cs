using System.ComponentModel.DataAnnotations;
using PolarisCar.Domain.Enums;

namespace PolarisCar.Application.Dtos.Auth;

/// <summary>
/// Represents a request to switch dashboard role context.
/// </summary>
public sealed class SwitchRoleRequest
{
    /// <summary>
    /// Gets or sets the requested active role context.
    /// </summary>
    [Required]
    public ApplicationRole RequestedRole { get; set; }
}