using StockManagement.Data.Models;

namespace StockManagement.Services.Orders
{
    public interface IOrderCompletionService
    {
        /// <summary>
        /// Complete the order.
        /// </summary>
        /// <param name="id">Id of the order.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        Task CompleteAsync(int id, CancellationToken cancellationToken);

        /// <summary>
        /// Complete the order.
        /// </summary>
        /// <param name="order">The order.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        Task CompleteAsync(Order order, CancellationToken cancellationToken);
    }
}
