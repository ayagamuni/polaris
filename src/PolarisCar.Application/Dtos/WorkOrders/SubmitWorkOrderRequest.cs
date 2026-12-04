using System.ComponentModel.DataAnnotations;

namespace PolarisCar.Application.Dtos.WorkOrders;

/// <summary>
/// Represents a request to submit a draft work order.
/// </summary>
public sealed class SubmitWorkOrderRequest
{
    /// <summary>
    /// Gets or sets the concurrency token.
    /// </summary>
    [Required]
    public string ConcurrencyToken { get; set; } = string.Empty;
}