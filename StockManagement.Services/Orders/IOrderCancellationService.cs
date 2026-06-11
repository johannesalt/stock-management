using StockManagement.Data.Models;

namespace StockManagement.Services.Orders
{
    public interface IOrderCancellationService
    {
        /// <summary>
        /// Cancel the order.
        /// </summary>
        /// <param name="id">Id of the order.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        Task CancelAsync(int id, CancellationToken cancellationToken = default);

        /// <summary>
        /// Cancel the order.
        /// </summary>
        /// <param name="order">The order to cancel.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        Task CancelAsync(Order order, CancellationToken cancellationToken = default);
    }
}
