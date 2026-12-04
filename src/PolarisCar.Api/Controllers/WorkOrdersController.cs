using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PolarisCar.Application.Contracts;
using PolarisCar.Application.Dtos.WorkOrders;
using PolarisCar.Application.Models;
using PolarisCar.Application.Queries;
using PolarisCar.Domain.Enums;

namespace PolarisCar.Api.Controllers;

/// <summary>
/// Handles work-order dashboard, lifecycle, attachment, and audit operations.
/// </summary>
[ApiController]
[Authorize]
[Route("api/work-orders")]
public sealed class WorkOrdersController : ControllerBase
{
    private readonly IWorkOrderService _workOrderService;
    private readonly ICurrentUserAccessor _currentUserAccessor;

    /// <summary>
    /// Initializes a new instance of the <see cref="WorkOrdersController"/> class.
    /// </summary>
    public WorkOrdersController(IWorkOrderService workOrderService, ICurrentUserAccessor currentUserAccessor)
    {
        _workOrderService = workOrderService;
        _currentUserAccessor = currentUserAccessor;
    }

    /// <summary>
    /// Gets the dashboard summary for the current role context.
    /// </summary>
    [HttpGet("dashboard")]
    [ProducesResponseType(typeof(DashboardSummaryDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<DashboardSummaryDto>> GetDashboardAsync(CancellationToken cancellationToken)
    {
        var actor = _currentUserAccessor.GetCurrent();
        var response = await _workOrderService.GetDashboardAsync(actor, cancellationToken);
        return Ok(response);
    }

    /// <summary>
    /// Lists work orders filtered for the current user and role context.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<WorkOrderListItemDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResult<WorkOrderListItemDto>>> ListAsync(
        [FromQuery] WorkOrderStatus? status,
        [FromQuery] WorkOrderSeverity? severity,
        [FromQuery] string? plant,
        [FromQuery] bool? overdue,
        [FromQuery] string? search,
        [FromQuery] bool includeDeleted = false,
        [FromQuery][Range(1, int.MaxValue)] int pageNumber = 1,
        [FromQuery][Range(1, 200)] int pageSize = 25,
        CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var actor = _currentUserAccessor.GetCurrent();
        var query = new WorkOrderListQuery(actor, status, severity, plant, overdue, search, pageNumber, pageSize, includeDeleted);
        var response = await _workOrderService.ListAsync(query, cancellationToken);
        return Ok(response);
    }

    /// <summary>
    /// Gets a single work order detail payload.
    /// </summary>
    [HttpGet("{id:guid}", Name = nameof(GetByIdAsync))]
    [ProducesResponseType(typeof(WorkOrderDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<WorkOrderDetailDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var actor = _currentUserAccessor.GetCurrent();
        var response = await _workOrderService.GetByIdAsync(actor, id, cancellationToken);
        return Ok(response);
    }

    /// <summary>
    /// Creates a new draft work order.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(WorkOrderDetailDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<WorkOrderDetailDto>> CreateAsync([FromBody] CreateWorkOrderRequest request, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var actor = _currentUserAccessor.GetCurrent();
        var response = await _workOrderService.CreateAsync(actor, request, cancellationToken);
        return CreatedAtRoute(nameof(GetByIdAsync), new { id = response.Id }, response);
    }

    /// <summary>
    /// Updates a work order according to the current user's permissions.
    /// </summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(WorkOrderDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<WorkOrderDetailDto>> UpdateAsync(Guid id, [FromBody] UpdateWorkOrderRequest request, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var actor = _currentUserAccessor.GetCurrent();
        var response = await _workOrderService.UpdateAsync(actor, id, request, cancellationToken);
        return Ok(response);
    }

    /// <summary>
    /// Submits a draft work order and auto-assigns workflow owners when needed.
    /// </summary>
    [HttpPost("{id:guid}/submit")]
    [ProducesResponseType(typeof(WorkOrderDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<WorkOrderDetailDto>> SubmitAsync(Guid id, [FromBody] SubmitWorkOrderRequest request, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var actor = _currentUserAccessor.GetCurrent();
        var response = await _workOrderService.SubmitAsync(actor, id, request.ConcurrencyToken, cancellationToken);
        return Ok(response);
    }

    /// <summary>
    /// Applies a workflow transition to a work order.
    /// </summary>
    [HttpPost("{id:guid}/transition")]
    [ProducesResponseType(typeof(WorkOrderDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<WorkOrderDetailDto>> TransitionAsync(Guid id, [FromBody] TransitionWorkOrderRequest request, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var actor = _currentUserAccessor.GetCurrent();
        var response = await _workOrderService.TransitionAsync(actor, id, request, cancellationToken);
        return Ok(response);
    }

    /// <summary>
    /// Uploads a draft attachment for the initiator.
    /// </summary>
    [HttpPost("{id:guid}/attachments")]
    [RequestSizeLimit(25L * 1024L * 1024L)]
    [ProducesResponseType(typeof(AttachmentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AttachmentDto>> AddAttachmentAsync(Guid id, IFormFile? file, CancellationToken cancellationToken)
    {
        if (file is null)
        {
            ModelState.AddModelError(nameof(file), "An attachment file is required.");
            return ValidationProblem(ModelState);
        }

        if (file.Length <= 0)
        {
            ModelState.AddModelError(nameof(file), "The attachment file must not be empty.");
            return ValidationProblem(ModelState);
        }

        await using var stream = file.OpenReadStream();
        var actor = _currentUserAccessor.GetCurrent();
        var response = await _workOrderService.AddAttachmentAsync(
            actor,
            id,
            new AttachmentUploadRequest(file.FileName, file.ContentType, file.Length, stream),
            cancellationToken);
        return Ok(response);
    }

    /// <summary>
    /// Deletes a draft attachment uploaded by the initiator.
    /// </summary>
    [HttpDelete("{id:guid}/attachments/{attachmentId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteAttachmentAsync(Guid id, Guid attachmentId, CancellationToken cancellationToken)
    {
        var actor = _currentUserAccessor.GetCurrent();
        await _workOrderService.DeleteAttachmentAsync(actor, id, attachmentId, cancellationToken);
        return NoContent();
    }

    /// <summary>
    /// Downloads an attachment for an accessible work order.
    /// </summary>
    [HttpGet("{id:guid}/attachments/{attachmentId:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DownloadAttachmentAsync(Guid id, Guid attachmentId, CancellationToken cancellationToken)
    {
        var actor = _currentUserAccessor.GetCurrent();
        var response = await _workOrderService.DownloadAttachmentAsync(actor, id, attachmentId, cancellationToken);
        return File(response.Content, response.ContentType, response.FileName);
    }

    /// <summary>
    /// Soft deletes a work order while keeping history for audit purposes.
    /// </summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> DeleteAsync(Guid id, [FromBody] DeleteWorkOrderRequest request, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var actor = _currentUserAccessor.GetCurrent();
        await _workOrderService.DeleteAsync(actor, id, request, cancellationToken);
        return NoContent();
    }
}
