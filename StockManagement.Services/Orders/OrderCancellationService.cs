using StockManagement.Data.Models;
using StockManagement.Data.Models.Enums;
using StockManagement.Repositories.OrderItems;
using StockManagement.Repositories.Orders;
using StockManagement.Repositories.StockKeepingUnitAllocations;
using StockManagement.Repositories.StockKeepingUnits;
using StockManagement.Services.OrderItems;
using StockManagement.Services.StockManagement;

namespace StockManagement.Services.Orders
{
    public class OrderCancellationService : IOrderCancellationService
    {
        /// <summary>
        /// Used to cancel order items.
        /// </summary>
        private readonly IOrderItemCancellationService _orderItemCancellationService;

        /// <summary>
        /// Used to retrieve the order items.
        /// </summary>
        private readonly IOrderItemRepository _orderItemRepository;

        /// <summary>
        /// Used to retrieve and update the orders.
        /// </summary>
        private readonly IOrderRepository _orderRepository;

        /// <summary>
        /// Used to retrieve the stock keeping unit allocations.
        /// </summary>
        private readonly IStockKeepingUnitAllocationRepository _stockKeepingUnitAllocationRepository;

        /// <summary>
        /// Used to retrieve the stock keeping units.
        /// </summary>
        private readonly IStockKeepingUnitRepository _stockKeepingUnitRepository;

        /// <summary>
        /// Initializes a new instance of the <see cref="OrderCancellationService" /> class.
        /// </summary>
        /// <param name="logger">Used to perform logging.</param>
        /// <param name="orderItemRepository">Used to retrieve the order items.</param>
        /// <param name="orderRepository">Used to retrieve and update the orders.</param>
        /// <param name="stockKeepingUnitAllocationRepository">Used to retrieve the stock keeping unit allocations.</param>
        /// <param name="stockKeepingUnitRepository">Used to retrieve the stock keeping units.</param>
        public OrderCancellationService(
            IOrderItemCancellationService orderItemCancellationService,
            IOrderItemRepository orderItemRepository,
            IOrderRepository orderRepository,
            IStockKeepingUnitAllocationRepository stockKeepingUnitAllocationRepository,
            IStockKeepingUnitRepository stockKeepingUnitRepository)
        {
            _orderItemCancellationService = orderItemCancellationService;
            _orderItemRepository = orderItemRepository;
            _orderRepository = orderRepository;
            _stockKeepingUnitAllocationRepository = stockKeepingUnitAllocationRepository;
            _stockKeepingUnitRepository = stockKeepingUnitRepository;
        }

        /// <inheritdoc />
        public async Task CancelAsync(int id, CancellationToken cancellationToken = default)
        {
            Order? order = await _orderRepository.GetByIdAsync(id, cancellationToken);
            if (order == null)
            {
                throw new EntityNotFoundException();
            }

            await CancelAsync(order, cancellationToken);
        }

        /// <inheritdoc />
        public async Task CancelAsync(Order order, CancellationToken cancellationToken = default)
        {
            // Gets the stock keeping unit allocations of the order (items)
            Allocations allocations = new Allocations(await _stockKeepingUnitAllocationRepository.GetByOrderIdAsync(order.Id, cancellationToken));

            // Gets the stock keeping units
            StockManagement.StockKeepingUnits stockKeepingUnits = new StockManagement.StockKeepingUnits(await _stockKeepingUnitRepository.GetAllAsync(cancellationToken));

            // Cancel all order items
            List<OrderItem> orderItems = await _orderItemRepository.GetByOrderIdAsync(order.Id, cancellationToken);
            foreach (OrderItem orderItem in orderItems)
            {
                _orderItemCancellationService.Cancel(allocations, orderItem, stockKeepingUnits);
            }

            // Update the order
            order.ModifiedOn = DateTimeOffset.Now;
            order.Status = OrderStatus.Canceled | OrderStatus.Processed;
            _orderRepository.Update(order);

            // Save the changes
            await _orderRepository.SaveAsync(cancellationToken);
        }
    }
}
