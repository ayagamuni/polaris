using PolarisCar.Domain.Entities;
using PolarisCar.Domain.Enums;

namespace PolarisCar.Application.Contracts;

/// <summary>
/// Defines persistence operations for work orders.
/// </summary>
public interface IWorkOrderRepository
{
    /// <summary>
    /// Gets a work order by identifier.
    /// </summary>
    /// <param name="id">The work order identifier.</param>
    /// <param name="includeDeleted">Whether deleted work orders may be returned.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The matching work order, or <c>null</c>.</returns>
    Task<WorkOrder?> GetByIdAsync(Guid id, bool includeDeleted, CancellationToken cancellationToken);

    /// <summary>
    /// Gets a paged list of work orders filtered for the current role context.
    /// </summary>
    /// <param name="query">The list query.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The filtered results and total count.</returns>
    Task<(IReadOnlyCollection<WorkOrder> Items, int TotalCount)> ListAsync(Queries.WorkOrderListQuery query, CancellationToken cancellationToken);

    /// <summary>
    /// Gets all work orders available to the current actor.
    /// </summary>
    /// <param name="actor">The active actor context.</param>
    /// <param name="includeDeleted">Whether deleted work orders may be returned.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The scoped work orders.</returns>
    Task<IReadOnlyCollection<WorkOrder>> GetForActorAsync(Models.ActorContext actor, bool includeDeleted, CancellationToken cancellationToken);

    /// <summary>
    /// Adds a work order to the persistence store.
    /// </summary>
    /// <param name="workOrder">The work order to add.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    Task AddAsync(WorkOrder workOrder, CancellationToken cancellationToken);

    /// <summary>
    /// Gets the next sequential CAR number.
    /// </summary>
    /// <param name="year">The calendar year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The next generated CAR number.</returns>
    Task<string> GetNextNumberAsync(int year, CancellationToken cancellationToken);

    /// <summary>
    /// Saves pending changes.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
