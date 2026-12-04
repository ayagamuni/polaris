using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using PolarisCar.Application.Contracts;
using PolarisCar.Application.Dtos.Common;
using PolarisCar.Application.Dtos.WorkOrders;
using PolarisCar.Application.Exceptions;
using PolarisCar.Application.Models;
using PolarisCar.Application.Options;
using PolarisCar.Application.Queries;
using PolarisCar.Domain.Entities;
using PolarisCar.Domain.Enums;
using PolarisCar.Domain.Exceptions;
using PolarisCar.Domain.Security;
using PolarisCar.Domain.Workflow;

namespace PolarisCar.Application.Services;

/// <summary>
/// Handles work order lifecycle, attachments, audit history, and notifications.
/// </summary>
public sealed class WorkOrderService : IWorkOrderService
{
    private readonly IWorkOrderRepository _workOrderRepository;
    private readonly IUserRepository _userRepository;
    private readonly IAttachmentStore _attachmentStore;
    private readonly INotificationOutboxRepository _notificationOutboxRepository;
    private readonly IClock _clock;
    private readonly AttachmentOptions _attachmentOptions;
    private readonly NotificationOptions _notificationOptions;

    /// <summary>
    /// Initializes a new instance of the <see cref="WorkOrderService"/> class.
    /// </summary>
    public WorkOrderService(
        IWorkOrderRepository workOrderRepository,
        IUserRepository userRepository,
        IAttachmentStore attachmentStore,
        INotificationOutboxRepository notificationOutboxRepository,
        IClock clock,
        AttachmentOptions attachmentOptions,
        NotificationOptions notificationOptions)
    {
        _workOrderRepository = workOrderRepository;
        _userRepository = userRepository;
        _attachmentStore = attachmentStore;
        _notificationOutboxRepository = notificationOutboxRepository;
        _clock = clock;
        _attachmentOptions = attachmentOptions;
        _notificationOptions = notificationOptions;
    }

    /// <inheritdoc />
    public async Task<DashboardSummaryDto> GetDashboardAsync(ActorContext actor, CancellationToken cancellationToken)
    {
        var workOrders = await _workOrderRepository.GetForActorAsync(actor, includeDeleted: false, cancellationToken);
        var today = _clock.Today();

        return new DashboardSummaryDto
        {
            DashboardRole = actor.ActiveRole,
            AvailableContexts = RolePolicy.GetAvailableContexts(actor.AssignedRoles),
            StatusCounts = workOrders
                .GroupBy(item => item.Status)
                .OrderBy(group => (int)group.Key)
                .Select(group => new StatusCountDto { Status = group.Key, Count = group.Count() })
                .ToArray(),
            SeverityCounts = workOrders
                .GroupBy(item => item.Severity)
                .OrderBy(group => (int)group.Key)
                .Select(group => new SeverityCountDto { Severity = group.Key, Count = group.Count() })
                .ToArray(),
            OverdueCount = workOrders.Count(item => item.DueDate is not null && item.DueDate < today && item.Status is not (WorkOrderStatus.Closed or WorkOrderStatus.Cancelled)),
            RecentWorkOrders = await MapListItemsAsync(workOrders.Take(8).ToArray(), cancellationToken),
        };
    }

    /// <inheritdoc />
    public async Task<PagedResult<WorkOrderListItemDto>> ListAsync(WorkOrderListQuery query, CancellationToken cancellationToken)
    {
        var (items, totalCount) = await _workOrderRepository.ListAsync(query, cancellationToken);
        var mappedItems = await MapListItemsAsync(items, cancellationToken);
        return new PagedResult<WorkOrderListItemDto>(mappedItems, totalCount, query.PageNumber, query.PageSize);
    }

    /// <inheritdoc />
    public async Task<WorkOrderDetailDto> GetByIdAsync(ActorContext actor, Guid id, CancellationToken cancellationToken)
    {
        var workOrder = await RequireAccessibleWorkOrderAsync(actor, id, includeDeleted: true, cancellationToken);
        return await MapDetailAsync(workOrder, actor, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<WorkOrderDetailDto> CreateAsync(ActorContext actor, CreateWorkOrderRequest request, CancellationToken cancellationToken)
    {
        EnsureCanCreateDraft(actor);
        ArgumentNullException.ThrowIfNull(request);

        var now = _clock.UtcNow();
        var workOrder = new WorkOrder
        {
            Id = Guid.NewGuid(),
            Number = await _workOrderRepository.GetNextNumberAsync(now.Year, cancellationToken),
            Title = request.Title.Trim(),
            Description = request.Description.Trim(),
            Source = request.Source,
            Severity = request.Severity,
            Plant = request.Plant.Trim(),
            Line = request.Line?.Trim(),
            PartNumber = request.PartNumber?.Trim(),
            InitiatorId = actor.UserId,
            Status = WorkOrderStatus.Draft,
            CreatedAtUtc = now,
            UpdatedAtUtc = now,
            ConcurrencyToken = Guid.NewGuid(),
        };

        ValidateDomain(workOrder);
        AddHistory(workOrder, actor, "Created draft work order.", null, workOrder.Status, null, null, null, null);

        await _workOrderRepository.AddAsync(workOrder, cancellationToken);
        await _workOrderRepository.SaveChangesAsync(cancellationToken);
        return await MapDetailAsync(workOrder, actor, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<WorkOrderDetailDto> UpdateAsync(ActorContext actor, Guid id, UpdateWorkOrderRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var workOrder = await RequireAccessibleWorkOrderAsync(actor, id, includeDeleted: false, cancellationToken);
        EnsureConcurrency(workOrder, request.ConcurrencyToken);
        EnsureCanUpdate(actor, workOrder, request);

        CaptureFieldChange(workOrder, actor, nameof(workOrder.Title), workOrder.Title, request.Title?.Trim());
        CaptureFieldChange(workOrder, actor, nameof(workOrder.Description), workOrder.Description, request.Description?.Trim());
        CaptureFieldChange(workOrder, actor, nameof(workOrder.Plant), workOrder.Plant, request.Plant?.Trim());
        CaptureFieldChange(workOrder, actor, nameof(workOrder.Line), workOrder.Line, request.Line?.Trim());
        CaptureFieldChange(workOrder, actor, nameof(workOrder.PartNumber), workOrder.PartNumber, request.PartNumber?.Trim());
        CaptureFieldChange(workOrder, actor, nameof(workOrder.ContainmentAction), workOrder.ContainmentAction, request.ContainmentAction?.Trim());
        CaptureFieldChange(workOrder, actor, nameof(workOrder.RootCause), workOrder.RootCause, request.RootCause?.Trim());
        CaptureFieldChange(workOrder, actor, nameof(workOrder.CorrectiveActionPlan), workOrder.CorrectiveActionPlan, request.CorrectiveActionPlan?.Trim());
        CaptureFieldChange(workOrder, actor, nameof(workOrder.VerificationNotes), workOrder.VerificationNotes, request.VerificationNotes?.Trim());

        if (workOrder.Source != request.Source)
        {
            AddHistory(workOrder, actor, "Updated field.", null, null, nameof(workOrder.Source), workOrder.Source.ToString(), request.Source.ToString(), null);
            workOrder.Source = request.Source;
        }

        if (workOrder.Severity != request.Severity)
        {
            AddHistory(workOrder, actor, "Updated field.", null, null, nameof(workOrder.Severity), workOrder.Severity.ToString(), request.Severity.ToString(), null);
            workOrder.Severity = request.Severity;
        }

        await UpdateAssigneesAsync(workOrder, actor, request, cancellationToken);

        if (workOrder.DueDate != request.DueDate)
        {
            AddHistory(workOrder, actor, "Updated field.", null, null, nameof(workOrder.DueDate), workOrder.DueDate?.ToString(), request.DueDate?.ToString(), null);
            workOrder.DueDate = request.DueDate;
        }

        workOrder.UpdatedAtUtc = _clock.UtcNow();
        workOrder.ConcurrencyToken = Guid.NewGuid();
        ValidateDomain(workOrder);

        await _workOrderRepository.SaveChangesAsync(cancellationToken);
        return await MapDetailAsync(workOrder, actor, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<WorkOrderDetailDto> SubmitAsync(ActorContext actor, Guid id, string concurrencyToken, CancellationToken cancellationToken)
    {
        var workOrder = await RequireAccessibleWorkOrderAsync(actor, id, includeDeleted: false, cancellationToken);
        EnsureConcurrency(workOrder, concurrencyToken);
        if (workOrder.Status != WorkOrderStatus.Draft)
        {
            throw new ConflictException("Only draft work orders can be submitted.");
        }

        if (workOrder.InitiatorId != actor.UserId && actor.ActiveRole == ApplicationRole.Initiator)
        {
            throw new ForbiddenException("Only the draft initiator can submit this work order.");
        }

        await AutoAssignAsync(workOrder, actor, cancellationToken);
        TryTransition(actor, workOrder, WorkOrderStatus.Open, null);
        AddHistory(workOrder, actor, "Submitted work order.", WorkOrderStatus.Draft, WorkOrderStatus.Open, null, null, null, null);
        workOrder.Status = WorkOrderStatus.Open;
        workOrder.UpdatedAtUtc = _clock.UtcNow();
        workOrder.ConcurrencyToken = Guid.NewGuid();

        await EnqueueStateChangeNotificationsAsync(workOrder, actor, "Work order opened", cancellationToken);
        await _workOrderRepository.SaveChangesAsync(cancellationToken);
        return await MapDetailAsync(workOrder, actor, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<WorkOrderDetailDto> TransitionAsync(ActorContext actor, Guid id, TransitionWorkOrderRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var workOrder = await RequireAccessibleWorkOrderAsync(actor, id, includeDeleted: false, cancellationToken);
        EnsureConcurrency(workOrder, request.ConcurrencyToken);
        EnsureCanTransition(actor, workOrder);

        var fromStatus = workOrder.Status;
        TryTransition(actor, workOrder, request.TargetStatus, request.Comment);
        workOrder.Status = request.TargetStatus;
        workOrder.UpdatedAtUtc = _clock.UtcNow();
        workOrder.ConcurrencyToken = Guid.NewGuid();
        if (request.TargetStatus == WorkOrderStatus.Closed)
        {
            workOrder.ClosedAtUtc = _clock.UtcNow();
        }

        AddHistory(workOrder, actor, "Changed workflow state.", fromStatus, request.TargetStatus, null, null, null, request.Comment?.Trim());
        await EnqueueStateChangeNotificationsAsync(workOrder, actor, $"Work order moved to {request.TargetStatus}", cancellationToken);
        await _workOrderRepository.SaveChangesAsync(cancellationToken);
        return await MapDetailAsync(workOrder, actor, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<AttachmentDto> AddAttachmentAsync(ActorContext actor, Guid id, AttachmentUploadRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var workOrder = await RequireAccessibleWorkOrderAsync(actor, id, includeDeleted: false, cancellationToken);
        EnsureCanManageAttachment(actor, workOrder);

        if (request.SizeBytes <= 0 || request.SizeBytes > _attachmentOptions.MaxFileSizeBytes)
        {
            throw new ConflictException($"Attachment size must be between 1 byte and {_attachmentOptions.MaxFileSizeBytes / (1024 * 1024)} MB.");
        }

        var activeAttachmentCount = workOrder.Attachments.Count(item => !item.IsDeleted);
        if (activeAttachmentCount >= _attachmentOptions.MaxFilesPerWorkOrder)
        {
            throw new ConflictException($"Only {_attachmentOptions.MaxFilesPerWorkOrder} active attachments are allowed per work order.");
        }

        var now = _clock.UtcNow();
        var storedName = Path.Combine(now.Year.ToString(), now.Month.ToString("00"), $"{Guid.NewGuid():N}-{Path.GetFileName(request.FileName)}");
        var buffer = new MemoryStream();
        await request.Content.CopyToAsync(buffer, cancellationToken);
        buffer.Position = 0;
        var hash = Convert.ToHexString(SHA256.HashData(buffer));
        buffer.Position = 0;
        await _attachmentStore.SaveAsync(storedName, buffer, cancellationToken);

        var attachment = new WorkOrderAttachment
        {
            Id = Guid.NewGuid(),
            WorkOrderId = workOrder.Id,
            FileName = Path.GetFileName(request.FileName),
            ContentType = string.IsNullOrWhiteSpace(request.ContentType) ? "application/octet-stream" : request.ContentType,
            SizeBytes = request.SizeBytes,
            StoredName = storedName,
            Sha256 = hash,
            UploadedById = actor.UserId,
            UploadedAtUtc = now,
        };

        workOrder.Attachments.Add(attachment);
        workOrder.UpdatedAtUtc = now;
        workOrder.ConcurrencyToken = Guid.NewGuid();
        AddHistory(workOrder, actor, "Added attachment.", null, null, nameof(WorkOrder.Attachments), null, attachment.FileName, null);

        await _workOrderRepository.SaveChangesAsync(cancellationToken);
        return new AttachmentDto
        {
            Id = attachment.Id,
            FileName = attachment.FileName,
            ContentType = attachment.ContentType,
            SizeBytes = attachment.SizeBytes,
            UploadedBy = actor.DisplayName,
            UploadedAtUtc = attachment.UploadedAtUtc,
            CanDelete = true,
        };
    }

    /// <inheritdoc />
    public async Task DeleteAttachmentAsync(ActorContext actor, Guid id, Guid attachmentId, CancellationToken cancellationToken)
    {
        var workOrder = await RequireAccessibleWorkOrderAsync(actor, id, includeDeleted: false, cancellationToken);
        EnsureCanManageAttachment(actor, workOrder);

        var attachment = workOrder.Attachments.SingleOrDefault(item => item.Id == attachmentId && !item.IsDeleted)
            ?? throw new NotFoundException("The requested attachment could not be found.");

        attachment.DeletedById = actor.UserId;
        attachment.DeletedAtUtc = _clock.UtcNow();
        workOrder.UpdatedAtUtc = _clock.UtcNow();
        workOrder.ConcurrencyToken = Guid.NewGuid();
        AddHistory(workOrder, actor, "Deleted attachment.", null, null, nameof(WorkOrder.Attachments), attachment.FileName, null, null);
        await _attachmentStore.DeleteAsync(attachment.StoredName, cancellationToken);
        await _workOrderRepository.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<AttachmentContentResult> DownloadAttachmentAsync(ActorContext actor, Guid id, Guid attachmentId, CancellationToken cancellationToken)
    {
        var workOrder = await RequireAccessibleWorkOrderAsync(actor, id, includeDeleted: true, cancellationToken);
        var attachment = workOrder.Attachments.SingleOrDefault(item => item.Id == attachmentId && !item.IsDeleted)
            ?? throw new NotFoundException("The requested attachment could not be found.");

        var stream = await _attachmentStore.OpenReadAsync(attachment.StoredName, cancellationToken);
        return new AttachmentContentResult(attachment.FileName, attachment.ContentType, stream);
    }

    /// <inheritdoc />
    public async Task DeleteAsync(ActorContext actor, Guid id, DeleteWorkOrderRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var workOrder = await RequireAccessibleWorkOrderAsync(actor, id, includeDeleted: false, cancellationToken);
        EnsureConcurrency(workOrder, request.ConcurrencyToken);
        if (actor.ActiveRole != ApplicationRole.Approver)
        {
            throw new ForbiddenException("Only approvers can delete work orders.");
        }

        if (workOrder.IsDeleted)
        {
            throw new ConflictException("The work order has already been deleted.");
        }

        workOrder.IsDeleted = true;
        workOrder.DeletedAtUtc = _clock.UtcNow();
        workOrder.DeletedById = actor.UserId;
        workOrder.DeleteReason = request.Reason.Trim();
        workOrder.UpdatedAtUtc = _clock.UtcNow();
        workOrder.ConcurrencyToken = Guid.NewGuid();
        AddHistory(workOrder, actor, "Soft deleted work order.", workOrder.Status, workOrder.Status, nameof(WorkOrder.IsDeleted), "False", "True", request.Reason.Trim());
        await EnqueueStateChangeNotificationsAsync(workOrder, actor, "Work order deleted", cancellationToken);
        await _workOrderRepository.SaveChangesAsync(cancellationToken);
    }

    private async Task<WorkOrder> RequireAccessibleWorkOrderAsync(ActorContext actor, Guid id, bool includeDeleted, CancellationToken cancellationToken)
    {
        var workOrder = await _workOrderRepository.GetByIdAsync(id, includeDeleted, cancellationToken)
            ?? throw new NotFoundException("The requested work order could not be found.");

        var isAccessible = actor.ActiveRole switch
        {
            ApplicationRole.Initiator => workOrder.InitiatorId == actor.UserId,
            ApplicationRole.Owner => workOrder.OwnerId == actor.UserId,
            ApplicationRole.Approver => workOrder.ApproverId == actor.UserId,
            _ => false,
        };

        if (!isAccessible)
        {
            throw new ForbiddenException("You are not authorized to access this work order.");
        }

        return workOrder;
    }

    private static void EnsureCanCreateDraft(ActorContext actor)
    {
        if (!RolePolicy.CanOperateAs(actor.AssignedRoles, ApplicationRole.Initiator))
        {
            throw new ForbiddenException("You are not authorized to create work orders.");
        }
    }

    private static void EnsureCanTransition(ActorContext actor, WorkOrder workOrder)
    {
        if (actor.ActiveRole == ApplicationRole.Owner && workOrder.OwnerId != actor.UserId)
        {
            throw new ForbiddenException("Only the assigned owner can change this work order.");
        }

        if (actor.ActiveRole == ApplicationRole.Approver && workOrder.ApproverId != actor.UserId)
        {
            throw new ForbiddenException("Only the assigned approver can change this work order.");
        }
    }

    private static void EnsureCanUpdate(ActorContext actor, WorkOrder workOrder, UpdateWorkOrderRequest request)
    {
        if (workOrder.Status == WorkOrderStatus.Draft)
        {
            if (actor.ActiveRole == ApplicationRole.Initiator && workOrder.InitiatorId != actor.UserId)
            {
                throw new ForbiddenException("Only the draft initiator can edit this work order.");
            }

            return;
        }

        if (actor.ActiveRole == ApplicationRole.Owner && workOrder.OwnerId != actor.UserId)
        {
            throw new ForbiddenException("Only the assigned owner can update this work order.");
        }

        if (actor.ActiveRole == ApplicationRole.Approver && workOrder.ApproverId != actor.UserId)
        {
            throw new ForbiddenException("Only the assigned approver can update this work order.");
        }

        if (actor.ActiveRole == ApplicationRole.Initiator)
        {
            throw new ForbiddenException("Initiators can only edit draft work orders.");
        }

        if (actor.ActiveRole == ApplicationRole.Owner && (request.OwnerId.HasValue || request.ApproverId.HasValue))
        {
            throw new ForbiddenException("Owners cannot reassign owner or approver roles.");
        }
    }

    private static void EnsureCanManageAttachment(ActorContext actor, WorkOrder workOrder)
    {
        if (actor.ActiveRole != ApplicationRole.Initiator || workOrder.InitiatorId != actor.UserId || workOrder.Status != WorkOrderStatus.Draft)
        {
            throw new ForbiddenException("Attachments can only be managed by the draft initiator.");
        }
    }

    private static void EnsureConcurrency(WorkOrder workOrder, string concurrencyToken)
    {
        if (!Guid.TryParse(concurrencyToken, out var token))
        {
            throw new ValidationException("ConcurrencyToken must be a valid GUID.");
        }

        if (token != workOrder.ConcurrencyToken)
        {
            throw new ConflictException("The work order has been updated by another user. Refresh and try again.");
        }
    }

    private void ValidateDomain(WorkOrder workOrder)
    {
        try
        {
            workOrder.ValidateCoreFields();
        }
        catch (DomainException exception)
        {
            throw new ConflictException(exception.Message);
        }
    }

    private void TryTransition(ActorContext actor, WorkOrder workOrder, WorkOrderStatus targetStatus, string? comment)
    {
        try
        {
            WorkOrderWorkflow.EnsureCanTransition(workOrder.Status, targetStatus, actor.ActiveRole, comment, workOrder);
        }
        catch (DomainException exception)
        {
            throw new ConflictException(exception.Message);
        }
    }

    private async Task AutoAssignAsync(WorkOrder workOrder, ActorContext actor, CancellationToken cancellationToken)
    {
        if (workOrder.OwnerId is null)
        {
            var owner = await _userRepository.GetFirstByRoleAsync(ApplicationRole.Owner, cancellationToken)
                ?? throw new ConflictException("No owner is configured in the system.");
            workOrder.OwnerId = owner.Id;
            AddHistory(workOrder, actor, "Auto-assigned owner.", null, null, nameof(workOrder.OwnerId), null, owner.Id.ToString(), null);
        }

        if (workOrder.ApproverId is null)
        {
            var approver = await _userRepository.GetFirstByRoleAsync(ApplicationRole.Approver, cancellationToken)
                ?? throw new ConflictException("No approver is configured in the system.");
            workOrder.ApproverId = approver.Id;
            AddHistory(workOrder, actor, "Auto-assigned approver.", null, null, nameof(workOrder.ApproverId), null, approver.Id.ToString(), null);
        }

        if (workOrder.DueDate is null)
        {
            workOrder.DueDate = _clock.Today().AddDays(14);
            AddHistory(workOrder, actor, "Auto-assigned due date.", null, null, nameof(workOrder.DueDate), null, workOrder.DueDate.ToString(), null);
        }

        try
        {
            workOrder.ValidateForOpen();
        }
        catch (DomainException exception)
        {
            throw new ConflictException(exception.Message);
        }
    }

    private async Task UpdateAssigneesAsync(WorkOrder workOrder, ActorContext actor, UpdateWorkOrderRequest request, CancellationToken cancellationToken)
    {
        if (request.OwnerId.HasValue && request.OwnerId != workOrder.OwnerId)
        {
            if (actor.ActiveRole != ApplicationRole.Approver)
            {
                throw new ForbiddenException("Only approvers can reassign the owner.");
            }

            var owner = await _userRepository.GetByIdAsync(request.OwnerId.Value, cancellationToken)
                ?? throw new NotFoundException("The selected owner could not be found.");
            EnsureUserHasRole(owner, ApplicationRole.Owner, "The selected user is not configured as an owner.");
            AddHistory(workOrder, actor, "Reassigned owner.", null, null, nameof(workOrder.OwnerId), workOrder.OwnerId?.ToString(), owner.Id.ToString(), null);
            workOrder.OwnerId = owner.Id;
        }

        if (request.ApproverId.HasValue && request.ApproverId != workOrder.ApproverId)
        {
            if (actor.ActiveRole != ApplicationRole.Approver)
            {
                throw new ForbiddenException("Only approvers can reassign the approver.");
            }

            var approver = await _userRepository.GetByIdAsync(request.ApproverId.Value, cancellationToken)
                ?? throw new NotFoundException("The selected approver could not be found.");
            EnsureUserHasRole(approver, ApplicationRole.Approver, "The selected user is not configured as an approver.");
            AddHistory(workOrder, actor, "Reassigned approver.", null, null, nameof(workOrder.ApproverId), workOrder.ApproverId?.ToString(), approver.Id.ToString(), null);
            workOrder.ApproverId = approver.Id;
        }
    }

    private static void EnsureUserHasRole(AppUser user, ApplicationRole role, string message)
    {
        if (!user.Roles.Any(item => item.Role == role))
        {
            throw new ConflictException(message);
        }
    }

    private void CaptureFieldChange(WorkOrder workOrder, ActorContext actor, string field, string? currentValue, string? newValue)
    {
        if (string.Equals(currentValue?.Trim(), newValue?.Trim(), StringComparison.Ordinal))
        {
            return;
        }

        AddHistory(workOrder, actor, "Updated field.", null, null, field, currentValue, newValue, null);
        typeof(WorkOrder).GetProperty(field)?.SetValue(workOrder, newValue);
    }

    private async Task<IReadOnlyCollection<WorkOrderListItemDto>> MapListItemsAsync(IEnumerable<WorkOrder> workOrders, CancellationToken cancellationToken)
    {
        var items = workOrders.ToArray();
        var users = await LoadUsersAsync(items, cancellationToken);
        var today = _clock.Today();
        return items.Select(item => new WorkOrderListItemDto
        {
            Id = item.Id,
            Number = item.Number,
            Title = item.Title,
            Status = item.Status,
            Severity = item.Severity,
            Plant = item.Plant,
            DueDate = item.DueDate,
            OwnerName = item.OwnerId.HasValue && users.TryGetValue(item.OwnerId.Value, out var owner) ? owner.DisplayName : null,
            ApproverName = item.ApproverId.HasValue && users.TryGetValue(item.ApproverId.Value, out var approver) ? approver.DisplayName : null,
            IsOverdue = item.DueDate is not null && item.DueDate < today && item.Status is not (WorkOrderStatus.Closed or WorkOrderStatus.Cancelled),
        }).ToArray();
    }

    private async Task<WorkOrderDetailDto> MapDetailAsync(WorkOrder workOrder, ActorContext actor, CancellationToken cancellationToken)
    {
        var users = await LoadUsersAsync([workOrder], cancellationToken);
        return new WorkOrderDetailDto
        {
            Id = workOrder.Id,
            Number = workOrder.Number,
            Status = workOrder.Status,
            Title = workOrder.Title,
            Description = workOrder.Description,
            Source = workOrder.Source,
            Severity = workOrder.Severity,
            Plant = workOrder.Plant,
            Line = workOrder.Line,
            PartNumber = workOrder.PartNumber,
            DueDate = workOrder.DueDate,
            ContainmentAction = workOrder.ContainmentAction,
            RootCause = workOrder.RootCause,
            CorrectiveActionPlan = workOrder.CorrectiveActionPlan,
            VerificationNotes = workOrder.VerificationNotes,
            Initiator = MapUser(users, workOrder.InitiatorId),
            Owner = workOrder.OwnerId.HasValue ? MapUser(users, workOrder.OwnerId.Value) : null,
            Approver = workOrder.ApproverId.HasValue ? MapUser(users, workOrder.ApproverId.Value) : null,
            AllowedActions = GetAllowedActions(actor, workOrder),
            Attachments = workOrder.Attachments
                .Where(item => !item.IsDeleted)
                .OrderByDescending(item => item.UploadedAtUtc)
                .Select(item => new AttachmentDto
                {
                    Id = item.Id,
                    FileName = item.FileName,
                    ContentType = item.ContentType,
                    SizeBytes = item.SizeBytes,
                    UploadedBy = users.TryGetValue(item.UploadedById, out var uploader) ? uploader.DisplayName : "Unknown",
                    UploadedAtUtc = item.UploadedAtUtc,
                    CanDelete = actor.ActiveRole == ApplicationRole.Initiator && actor.UserId == workOrder.InitiatorId && workOrder.Status == WorkOrderStatus.Draft,
                })
                .ToArray(),
            History = workOrder.History
                .OrderByDescending(item => item.TimestampUtc)
                .Select(item => new HistoryEntryDto
                {
                    Id = item.Id,
                    TimestampUtc = item.TimestampUtc,
                    UserName = item.UserName,
                    ActorRole = item.ActorRole,
                    Action = item.Action,
                    FromStatus = item.FromStatus?.ToString(),
                    ToStatus = item.ToStatus?.ToString(),
                    Field = item.Field,
                    OldValue = item.OldValue,
                    NewValue = item.NewValue,
                    Comment = item.Comment,
                })
                .ToArray(),
            ConcurrencyToken = workOrder.ConcurrencyToken.ToString(),
            CanAddAttachment = actor.ActiveRole == ApplicationRole.Initiator && actor.UserId == workOrder.InitiatorId && workOrder.Status == WorkOrderStatus.Draft,
        };
    }

    private async Task<Dictionary<Guid, AppUser>> LoadUsersAsync(IEnumerable<WorkOrder> workOrders, CancellationToken cancellationToken)
    {
        var userIds = workOrders
            .SelectMany(item => new[]
            {
                item.InitiatorId,
                item.OwnerId,
                item.ApproverId,
            })
            .Where(item => item.HasValue)
            .Select(item => item!.Value)
            .Concat(workOrders.SelectMany(item => item.Attachments.Select(attachment => attachment.UploadedById)))
            .Distinct()
            .ToArray();

        var users = await _userRepository.GetByIdsAsync(userIds, cancellationToken);
        return users.ToDictionary(item => item.Id);
    }

    private static UserSummaryDto MapUser(IReadOnlyDictionary<Guid, AppUser> users, Guid userId)
    {
        if (!users.TryGetValue(userId, out var user))
        {
            return new UserSummaryDto { Id = userId, DisplayName = "Unknown", Email = string.Empty };
        }

        return new UserSummaryDto
        {
            Id = user.Id,
            DisplayName = user.DisplayName,
            Email = user.Email,
        };
    }

    private static IReadOnlyCollection<AllowedActionDto> GetAllowedActions(ActorContext actor, WorkOrder workOrder)
    {
        var actions = new List<AllowedActionDto>();

        if (workOrder.Status == WorkOrderStatus.Draft && actor.ActiveRole == ApplicationRole.Initiator && actor.UserId == workOrder.InitiatorId)
        {
            actions.Add(new AllowedActionDto { Key = "edit-draft", Label = "Edit draft" });
            actions.Add(new AllowedActionDto { Key = "submit", Label = "Submit" });
            actions.Add(new AllowedActionDto { Key = "add-attachment", Label = "Add attachment" });
        }

        if (actor.ActiveRole is ApplicationRole.Owner or ApplicationRole.Approver)
        {
            actions.Add(new AllowedActionDto { Key = "update", Label = "Update" });
        }

        if (actor.ActiveRole == ApplicationRole.Approver)
        {
            actions.Add(new AllowedActionDto { Key = "close", Label = "Close" });
            actions.Add(new AllowedActionDto { Key = "send-back", Label = "Send back" });
            actions.Add(new AllowedActionDto { Key = "cancel", Label = "Cancel" });
            actions.Add(new AllowedActionDto { Key = "reassign", Label = "Reassign" });
            actions.Add(new AllowedActionDto { Key = "soft-delete", Label = "Delete" });
        }

        return actions;
    }

    private async Task EnqueueStateChangeNotificationsAsync(WorkOrder workOrder, ActorContext actor, string subjectPrefix, CancellationToken cancellationToken)
    {
        var users = await LoadUsersAsync([workOrder], cancellationToken);
        var recipients = new[]
        {
            workOrder.InitiatorId,
            workOrder.OwnerId,
            workOrder.ApproverId,
        }
        .Where(id => id.HasValue)
        .Select(id => id!.Value)
        .Distinct()
        .Select(id => users[id])
        .Where(user => !string.IsNullOrWhiteSpace(user.Email))
        .ToArray();

        var attachments = workOrder.Attachments
            .Where(item => !item.IsDeleted)
            .Select(item => new NotificationAttachment(item.FileName, item.ContentType, item.StoredName))
            .ToArray();

        var detailUrl = $"{_notificationOptions.AppBaseUrl.TrimEnd('/')}/work-orders/{workOrder.Id}";
        var htmlBody = new StringBuilder()
            .Append($"<h2>{subjectPrefix}</h2>")
            .Append($"<p><strong>Work Order:</strong> {workOrder.Number}</p>")
            .Append($"<p><strong>Title:</strong> {System.Net.WebUtility.HtmlEncode(workOrder.Title)}</p>")
            .Append($"<p><strong>Status:</strong> {workOrder.Status}</p>")
            .Append($"<p><strong>Plant:</strong> {System.Net.WebUtility.HtmlEncode(workOrder.Plant)}</p>")
            .Append($"<p><strong>Severity:</strong> {workOrder.Severity}</p>")
            .Append($"<p><strong>Updated By:</strong> {System.Net.WebUtility.HtmlEncode(actor.DisplayName)} ({actor.ActiveRole})</p>")
            .Append($"<p><strong>Description:</strong> {System.Net.WebUtility.HtmlEncode(workOrder.Description)}</p>")
            .Append($"<p><a href=\"{detailUrl}\">Open work order</a></p>")
            .ToString();

        foreach (var recipient in recipients)
        {
            var payload = new
            {
                Subject = $"{subjectPrefix}: {workOrder.Number}",
                HtmlBody = htmlBody,
                Attachments = attachments,
            };

            await _notificationOutboxRepository.AddAsync(new NotificationOutboxMessage
            {
                Id = Guid.NewGuid(),
                WorkOrderId = workOrder.Id,
                EventType = subjectPrefix,
                Channel = "Email",
                Recipient = recipient.Email,
                RecipientUserId = recipient.Id,
                PayloadJson = JsonSerializer.Serialize(payload),
                DedupKey = $"{workOrder.Id}:{subjectPrefix}:{recipient.Id}:{workOrder.ConcurrencyToken}",
                CreatedAtUtc = _clock.UtcNow(),
                NextAttemptAtUtc = _clock.UtcNow(),
            }, cancellationToken);
        }
    }

    private void AddHistory(
        WorkOrder workOrder,
        ActorContext actor,
        string action,
        WorkOrderStatus? fromStatus,
        WorkOrderStatus? toStatus,
        string? field,
        string? oldValue,
        string? newValue,
        string? comment)
    {
        workOrder.History.Add(new WorkOrderHistory
        {
            WorkOrderId = workOrder.Id,
            TimestampUtc = _clock.UtcNow(),
            UserId = actor.UserId,
            UserName = actor.DisplayName,
            ActorRole = actor.ActiveRole,
            Action = action,
            FromStatus = fromStatus,
            ToStatus = toStatus,
            Field = field,
            OldValue = oldValue,
            NewValue = newValue,
            Comment = comment,
        });
    }
}
