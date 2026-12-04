namespace PolarisCar.Application.Models;

/// <summary>
/// Represents an incoming attachment upload.
/// </summary>
public sealed record AttachmentUploadRequest(string FileName, string ContentType, long SizeBytes, Stream Content);