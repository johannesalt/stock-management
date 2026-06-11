using StockManagement.Data.Models;
using StockManagement.Services.StockManagement;

namespace StockManagement.Services.OrderItems
{
    public interface IOrderItemCancellationService
    {
        /// <summary>
        /// Cancel the order item.
        /// </summary>
        /// <param name="allocations">The stock keeping unit allocations.</param>
        /// <param name="orderItem">The order item to cancel.</param>
        /// <param name="stockKeepingUnits">The stock keeping units.</param>
        void Cancel(Allocations allocations, OrderItem orderItem, StockManagement.StockKeepingUnits stockKeepingUnits);

        /// <summary>
        /// Cancel the order item.
        /// </summary>
        /// <param name="id">Id of the order item.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        Task CancelAsync(OrderItemId id, CancellationToken cancellationToken = default);

        /// <summary>
        /// Cancel the order item.
        /// </summary>
        /// <param name="item">The order item to cancel.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        Task CancelAsync(OrderItem item, CancellationToken cancellationToken = default);
    }
}
