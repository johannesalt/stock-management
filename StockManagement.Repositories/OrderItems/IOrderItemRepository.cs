using StockManagement.Data.Models;

namespace StockManagement.Repositories.OrderItems
{
    public interface IOrderItemRepository : IRepository<OrderItem>
    {
        /// <summary>
        /// Gets the total number of order items.
        /// </summary>
        /// <param name="orderId">The order Id.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns>Total number of order items.</returns>
        Task<int> CountByOrderIdAsync(int orderId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets the order item by Id.
        /// </summary>
        /// <param name="id">Id of the order item.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns>The order item.</returns>
        Task<OrderItem?> GetByIdAsync(OrderItemId id, CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets the order items by Ids.
        /// </summary>
        /// <param name="ids">Ids of the order items.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns>The order items.</returns>
        Task<List<OrderItem>> GetByIdsAsync(IEnumerable<OrderItemId> ids, CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets the order items by order Id.
        /// </summary>
        /// <param name="orderId">The order Id.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns>The order items.</returns>
        Task<List<OrderItem>> GetByOrderIdAsync(int orderId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets the order items by order Id.
        /// </summary>
        /// <param name="orderId">The order Id.</param>
        /// <param name="pageNumber">Current page number.</param>
        /// <param name="pageSize">Number of items to display per page.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns>The order items.</returns>
        Task<List<OrderItem>> GetByOrderIdAsync(int orderId, int pageNumber, int pageSize, CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets the order items that are neither canceled nor delivered by material Id.
        /// </summary>
        /// <param name="materialId">The material Id.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns>The order items.</returns>
        Task<List<OrderItem>> GetNeitherCanceledNorDeliveredByMaterialIdAsync(int materialId, CancellationToken cancellationToken = default);
    }
}