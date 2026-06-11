using StockManagement.Data.Models;

namespace StockManagement.Services.Orders
{
    public interface IOrderService
    {
        /// <summary>
        /// Adds the specified order.
        /// </summary>
        /// <param name="order">The order to add.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        Task<Order> AddAsync(Order order, CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets the total number of orders.
        /// </summary>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns>Total number of orders.</returns>
        Task<int> CountAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets all orders.
        /// </summary>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns>The orders.</returns>
        Task<List<Order>> GetAllAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets all orders.
        /// </summary>
        /// <param name="pageNumber">Current page number.</param>
        /// <param name="pageSize">Number of items to display per page.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns>The orders.</returns>
        Task<List<Order>> GetAllAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets the order by Id.
        /// </summary>
        /// <param name="id">Id of the order.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns>The order or null.</returns>
        Task<Order?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets the orders by Ids.
        /// </summary>
        /// <param name="ids">The Ids.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns>The orders.</returns>
        Task<List<Order>> GetByIdsAsync(IEnumerable<int> ids, CancellationToken cancellationToken = default);

        /// <summary>
        /// Enforce reprocessing of the order.
        /// </summary>
        /// <param name="id">Id of the order.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        Task EnforceReprocessingAsync(int id, CancellationToken cancellationToken = default);

        /// <summary>
        /// Updates the specified order.
        /// </summary>
        /// <param name="order">The order to update.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        Task UpdateAsync(Order order, CancellationToken cancellationToken);
    }
}
