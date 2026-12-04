using PolarisCar.Application.Dtos.WorkOrders;
using PolarisCar.Application.Models;
using PolarisCar.Application.Queries;

namespace PolarisCar.Application.Contracts;

/// <summary>
/// Orchestrates corrective action work order use cases.
/// </summary>
public interface IWorkOrderService
{
    /// <summary>
    /// Gets the dashboard summary for the current role context.
    /// </summary>
    Task<DashboardSummaryDto> GetDashboardAsync(ActorContext actor, CancellationToken cancellationToken);

    /// <summary>
    /// Gets a filtered page of work orders.
    /// </summary>
    Task<PagedResult<WorkOrderListItemDto>> ListAsync(WorkOrderListQuery query, CancellationToken cancellationToken);

    /// <summary>
    /// Gets a detailed work order payload.
    /// </summary>
    Task<WorkOrderDetailDto> GetByIdAsync(ActorContext actor, Guid id, CancellationToken cancellationToken);

    /// <summary>
    /// Creates a draft work order.
    /// </summary>
    Task<WorkOrderDetailDto> CreateAsync(ActorContext actor, CreateWorkOrderRequest request, CancellationToken cancellationToken);

    /// <summary>
    /// Updates a work order.
    /// </summary>
    Task<WorkOrderDetailDto> UpdateAsync(ActorContext actor, Guid id, UpdateWorkOrderRequest request, CancellationToken cancellationToken);

    /// <summary>
    /// Opens a draft work order.
    /// </summary>
    Task<WorkOrderDetailDto> SubmitAsync(ActorContext actor, Guid id, string concurrencyToken, CancellationToken cancellationToken);

    /// <summary>
    /// Applies a workflow transition.
    /// </summary>
    Task<WorkOrderDetailDto> TransitionAsync(ActorContext actor, Guid id, TransitionWorkOrderRequest request, CancellationToken cancellationToken);

    /// <summary>
    /// Adds an attachment to a draft work order.
    /// </summary>
    Task<AttachmentDto> AddAttachmentAsync(ActorContext actor, Guid id, AttachmentUploadRequest request, CancellationToken cancellationToken);

    /// <summary>
    /// Deletes a draft attachment.
    /// </summary>
    Task DeleteAttachmentAsync(ActorContext actor, Guid id, Guid attachmentId, CancellationToken cancellationToken);

    /// <summary>
    /// Downloads an attachment.
    /// </summary>
    Task<AttachmentContentResult> DownloadAttachmentAsync(ActorContext actor, Guid id, Guid attachmentId, CancellationToken cancellationToken);

    /// <summary>
    /// Soft deletes a work order.
    /// </summary>
    Task DeleteAsync(ActorContext actor, Guid id, DeleteWorkOrderRequest request, CancellationToken cancellationToken);
}