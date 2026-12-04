using Microsoft.EntityFrameworkCore;
using PolarisCar.Application.Contracts;
using PolarisCar.Application.Models;
using PolarisCar.Application.Queries;
using PolarisCar.Domain.Entities;
using PolarisCar.Domain.Enums;
using PolarisCar.Infrastructure.Persistence;

namespace PolarisCar.Infrastructure.Repositories;

/// <summary>
/// EF Core implementation of <see cref="IWorkOrderRepository"/>.
/// </summary>
public sealed class WorkOrderRepository : IWorkOrderRepository
{
    private readonly PolarisCarDbContext _dbContext;

    /// <summary>
    /// Initializes a new instance of the <see cref="WorkOrderRepository"/> class.
    /// </summary>
    public WorkOrderRepository(PolarisCarDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    /// <inheritdoc />
    public Task<WorkOrder?> GetByIdAsync(Guid id, bool includeDeleted, CancellationToken cancellationToken)
    {
        return BuildBaseQuery(includeDeleted)
            .Include(x => x.Attachments)
            .Include(x => x.History)
            .SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<(IReadOnlyCollection<WorkOrder> Items, int TotalCount)> ListAsync(WorkOrderListQuery query, CancellationToken cancellationToken)
    {
        var filteredQuery = ApplyFilters(BuildBaseQuery(query.IncludeDeleted), query);
        var totalCount = await filteredQuery.CountAsync(cancellationToken);
        var items = await filteredQuery
            .OrderByDescending(x => x.UpdatedAtUtc)
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyCollection<WorkOrder>> GetForActorAsync(ActorContext actor, bool includeDeleted, CancellationToken cancellationToken)
    {
        var query = ApplyActorFilter(BuildBaseQuery(includeDeleted), actor)
            .Include(x => x.Attachments)
            .Include(x => x.History)
            .OrderByDescending(x => x.UpdatedAtUtc);

        return await query.ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public Task AddAsync(WorkOrder workOrder, CancellationToken cancellationToken)
    {
        return _dbContext.WorkOrders.AddAsync(workOrder, cancellationToken).AsTask();
    }

    /// <inheritdoc />
    public async Task<string> GetNextNumberAsync(int year, CancellationToken cancellationToken)
    {
        var prefix = $"CAR-{year}-";
        var existingNumbers = await _dbContext.WorkOrders
            .Where(x => x.Number.StartsWith(prefix))
            .Select(x => x.Number)
            .ToListAsync(cancellationToken);

        var nextValue = existingNumbers
            .Select(x => int.TryParse(x[prefix.Length..], out var value) ? value : 0)
            .DefaultIfEmpty(0)
            .Max() + 1;

        return $"{prefix}{nextValue:0000}";
    }

    /// <inheritdoc />
    public Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        return _dbContext.SaveChangesAsync(cancellationToken);
    }

    private IQueryable<WorkOrder> BuildBaseQuery(bool includeDeleted)
    {
        var query = _dbContext.WorkOrders.AsQueryable();
        if (!includeDeleted)
        {
            query = query.Where(x => !x.IsDeleted);
        }

        return query;
    }

    private static IQueryable<WorkOrder> ApplyFilters(IQueryable<WorkOrder> query, WorkOrderListQuery request)
    {
        query = ApplyActorFilter(query, request.Actor);

        if (request.Status.HasValue)
        {
            query = query.Where(x => x.Status == request.Status.Value);
        }

        if (request.Severity.HasValue)
        {
            query = query.Where(x => x.Severity == request.Severity.Value);
        }

        if (!string.IsNullOrWhiteSpace(request.Plant))
        {
            var plant = request.Plant.Trim();
            query = query.Where(x => x.Plant == plant);
        }

        if (request.Overdue == true)
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow.Date);
            query = query.Where(x => x.DueDate != null && x.DueDate < today && x.Status != WorkOrderStatus.Closed && x.Status != WorkOrderStatus.Cancelled);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim();
            query = query.Where(x =>
                x.Number.Contains(search) ||
                x.Title.Contains(search) ||
                x.Description.Contains(search) ||
                x.Plant.Contains(search));
        }

        return query;
    }

    private static IQueryable<WorkOrder> ApplyActorFilter(IQueryable<WorkOrder> query, ActorContext actor)
    {
        return actor.ActiveRole switch
        {
            ApplicationRole.Initiator => query.Where(x => x.InitiatorId == actor.UserId),
            ApplicationRole.Owner => query.Where(x => x.OwnerId == actor.UserId),
            ApplicationRole.Approver => query.Where(x => x.ApproverId == actor.UserId),
            _ => query.Where(_ => false),
        };
    }
}
