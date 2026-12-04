namespace PolarisCar.Application.Options;

/// <summary>
/// Stores attachment validation and storage settings.
/// </summary>
public sealed class AttachmentOptions
{
    /// <summary>
    /// Gets or sets the root folder used for private attachment storage.
    /// </summary>
    public string RootPath { get; set; } = "App_Data\\attachments";

    /// <summary>
    /// Gets or sets the maximum allowed upload size in bytes.
    /// </summary>
    public long MaxFileSizeBytes { get; set; } = 25L * 1024L * 1024L;

    /// <summary>
    /// Gets or sets the maximum number of active files on a work order.
    /// </summary>
    public int MaxFilesPerWorkOrder { get; set; } = 20;
}
