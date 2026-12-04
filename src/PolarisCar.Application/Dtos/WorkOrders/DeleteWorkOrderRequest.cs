using System.ComponentModel.DataAnnotations;

namespace PolarisCar.Application.Dtos.WorkOrders;

/// <summary>
/// Represents a soft-delete request.
/// </summary>
public sealed class DeleteWorkOrderRequest
{
    /// <summary>
    /// Gets or sets the delete reason.
    /// </summary>
    [Required]
    [MaxLength(4000)]
    public string Reason { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the concurrency token.
    /// </summary>
    [Required]
    public string ConcurrencyToken { get; set; } = string.Empty;
}
