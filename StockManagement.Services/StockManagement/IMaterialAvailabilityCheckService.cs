using StockManagement.Data.Models;

namespace StockManagement.Services.StockManagement
{
    public interface IMaterialAvailabilityCheckService
    {
        /// <summary>
        /// Process the order.
        /// </summary>
        /// <param name="order">The order to process.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns>A task object represent the operation.</returns>
        Task ProcessAsync(Order order, CancellationToken cancellationToken);
    }
}
