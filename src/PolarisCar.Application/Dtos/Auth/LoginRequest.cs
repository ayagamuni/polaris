using System.ComponentModel.DataAnnotations;

namespace PolarisCar.Application.Dtos.Auth;

/// <summary>
/// Represents a login request.
/// </summary>
public sealed class LoginRequest
{
    /// <summary>
    /// Gets or sets the username or e-mail address.
    /// </summary>
    [Required]
    [MaxLength(100)]
    public string UserName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the plain-text password.
    /// </summary>
    [Required]
    [MaxLength(200)]
    public string Password { get; set; } = string.Empty;

}
