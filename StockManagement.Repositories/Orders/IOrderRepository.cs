using StockManagement.Data.Models;

namespace StockManagement.Repositories.Orders
{
    public interface IOrderRepository : IRepository<Order>
    {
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
        /// Gets the orders by Ids.
        /// </summary>
        /// <param name="ids">The Ids of the orders.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns>The orders.</returns>
        Task<List<Order>> GetByIdsAsync(IEnumerable<int> ids, CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets the orders that are neither canceled nor delivered by Ids.
        /// </summary>
        /// <param name="ids">The Ids of the orders.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns>The orders.</returns>
        Task<List<Order>> GetNeitherCanceledNorDeliveredByIdsAsync(IEnumerable<int> ids, CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets the next order to process.
        /// </summary>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns>Next order to process.</returns>
        Task<Order?> GetNextOrderAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets the next material check required order to process.
        /// </summary>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns>Next material check required order to process.</returns>
        Task<Order?> GetNextMaterialCheckRequiredAsync(CancellationToken cancellationToken = default);
    }
}