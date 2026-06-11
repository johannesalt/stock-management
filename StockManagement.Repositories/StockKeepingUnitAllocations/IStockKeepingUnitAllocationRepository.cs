using StockManagement.Data.Models;

namespace StockManagement.Repositories.StockKeepingUnitAllocations
{
    public interface IStockKeepingUnitAllocationRepository : IRepository<StockKeepingUnitAllocation>
    {
        /// <summary>
        /// Gets the stock keeping unit allocations by order Id.
        /// </summary>
        /// <param name="orderId">Id of the order.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns>Stock keeping unit allocations.</returns>
        Task<List<StockKeepingUnitAllocation>> GetByOrderIdAsync(int orderId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets the stock keeping unit allocations by order item Id.
        /// </summary>
        /// <param name="orderItemId">Id of the order item.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns>Stock keeping unit allocations.</returns>
        Task<List<StockKeepingUnitAllocation>> GetByOrderItemIdAsync(OrderItemId orderItemId, CancellationToken cancellationToken = default);
    }
}
