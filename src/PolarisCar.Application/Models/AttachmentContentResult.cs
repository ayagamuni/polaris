namespace PolarisCar.Application.Models;

/// <summary>
/// Represents attachment download content.
/// </summary>
public sealed record AttachmentContentResult(string FileName, string ContentType, Stream Content);