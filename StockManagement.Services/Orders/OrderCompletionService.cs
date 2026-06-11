using StockManagement.Data.Models;
using StockManagement.Data.Models.Enums;
using StockManagement.Repositories.OrderItems;
using StockManagement.Repositories.Orders;
using StockManagement.Repositories.StockKeepingUnitAllocations;
using StockManagement.Repositories.StockKeepingUnits;
using StockManagement.Services.StockManagement;

namespace StockManagement.Services.Orders
{
    public class OrderCompletionService : IOrderCompletionService
    {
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
        /// Initializes a new instance of the <see cref="OrderCompletionService" /> class.
        /// </summary>
        /// <param name="orderItemRepository">Used to retrieve the order items.</param>
        /// <param name="orderRepository">Used to retrieve and update the orders.</param>
        /// <param name="stockKeepingUnitAllocationRepository">Used to retrieve the stock keeping unit allocations.</param>
        /// <param name="stockKeepingUnitRepository">Used to retrieve the stock keeping units.</param>
        public OrderCompletionService(
            IOrderItemRepository orderItemRepository,
            IOrderRepository orderRepository,
            IStockKeepingUnitAllocationRepository stockKeepingUnitAllocationRepository,
            IStockKeepingUnitRepository stockKeepingUnitRepository)
        {
            _orderItemRepository = orderItemRepository;
            _orderRepository = orderRepository;
            _stockKeepingUnitAllocationRepository = stockKeepingUnitAllocationRepository;
            _stockKeepingUnitRepository = stockKeepingUnitRepository;
        }

        /// <inheritdoc />
        public async Task CompleteAsync(int id, CancellationToken cancellationToken)
        {
            Order? order = await _orderRepository.GetByIdAsync(id, cancellationToken);
            if (order == null)
            {
                throw new EntityNotFoundException();
            }

            await CompleteAsync(order, cancellationToken);
        }

        /// <inheritdoc />
        public async Task CompleteAsync(Order order, CancellationToken cancellationToken)
        {
            if (!order.Status.HasFlag(OrderStatus.Allocated))
            {
                throw new InvalidDataException();
            }

            // Gets the stock keeping unit allocations of the order (items)
            Allocations allocations = new Allocations(await _stockKeepingUnitAllocationRepository.GetByOrderIdAsync(order.Id, cancellationToken));

            // Gets the stock keeping units
            int[] ids = allocations.Values
                .Select(allocation => allocation.StockKeepingUnitId)
                .Distinct()
                .ToArray();
            StockManagement.StockKeepingUnits stockKeepingUnits = new StockManagement.StockKeepingUnits(await _stockKeepingUnitRepository.GetByIdsAsync(ids, cancellationToken));

            // Complete all order items
            List<OrderItem> orderItems = await _orderItemRepository.GetByOrderIdAsync(order.Id, cancellationToken);
            foreach (OrderItem orderItem in orderItems)
            {
                Complete(allocations, orderItem, stockKeepingUnits);
            }

            order.ModifiedOn = DateTimeOffset.Now;
            order.Status = OrderStatus.Delivered | OrderStatus.Processed;
            _orderRepository.Update(order);

            await _orderRepository.SaveAsync(cancellationToken);
        }

        /// <summary>
        /// Complete the order item.
        /// </summary>
        /// <param name="allocations">The stock keeping unit allocations.</param>
        /// <param name="orderItem">The order item.</param>
        /// <param name="stockKeepingUnits">The stock keeping units.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        private void Complete(Allocations allocations, OrderItem orderItem, StockManagement.StockKeepingUnits stockKeepingUnits)
        {
            if (orderItem.Status.HasFlag(OrderStatus.Delivered) || orderItem.Status.HasFlag(OrderStatus.Canceled))
            {
                return;
            }

            foreach (StockKeepingUnitAllocation allocation in allocations.GetByOrderItemId(orderItem))
            {
                if (allocation.Status != StockKeepingUnitAllocationStatus.Allocated)
                {
                    continue;
                }

                StockKeepingUnit? stockKeepingUnit = stockKeepingUnits.GetById(allocation.StockKeepingUnitId);
                if (stockKeepingUnit == null)
                {
                    continue;
                }

                allocation.Status = StockKeepingUnitAllocationStatus.Delivered;
                _stockKeepingUnitAllocationRepository.Update(allocation);

                stockKeepingUnit.Quantity -= allocation.Quantity;
                _stockKeepingUnitRepository.Update(stockKeepingUnit);
            }

            orderItem.Status = OrderStatus.Delivered | OrderStatus.Processed;
            _orderItemRepository.Update(orderItem);
        }
    }
}
