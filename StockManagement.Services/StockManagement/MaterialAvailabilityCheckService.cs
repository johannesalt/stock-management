using Microsoft.Extensions.Logging;
using StockManagement.Data.Models;
using StockManagement.Data.Models.Enums;
using StockManagement.Repositories.OrderItems;
using StockManagement.Repositories.Orders;
using StockManagement.Repositories.StockKeepingUnitAllocations;
using StockManagement.Repositories.StockKeepingUnits;

namespace StockManagement.Services.StockManagement
{
    public class MaterialAvailabilityCheckService : IMaterialAvailabilityCheckService
    {
        /// <summary>
        /// Used to perform logging.
        /// </summary>
        private readonly ILogger _logger;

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
        /// Initializes a new instance of the <see cref="MaterialAvailabilityCheckService" /> class.
        /// </summary>
        /// <param name="logger">Used to perform logging.</param>
        /// <param name="orderItemRepository">Used to retrieve the order items.</param>
        /// <param name="orderRepository">Used to retrieve and update the orders.</param>
        /// <param name="stockKeepingUnitAllocationRepository">Used to retrieve the stock keeping unit allocations.</param>
        /// <param name="stockKeepingUnitRepository">Used to retrieve the stock keeping units.</param>
        public MaterialAvailabilityCheckService(
            ILogger<MaterialAvailabilityCheckService> logger,
            IOrderItemRepository orderItemRepository,
            IOrderRepository orderRepository,
            IStockKeepingUnitAllocationRepository stockKeepingUnitAllocationRepository,
            IStockKeepingUnitRepository stockKeepingUnitRepository)
        {
            _logger = logger;
            _orderItemRepository = orderItemRepository;
            _orderRepository = orderRepository;
            _stockKeepingUnitAllocationRepository = stockKeepingUnitAllocationRepository;
            _stockKeepingUnitRepository = stockKeepingUnitRepository;
        }

        /// <inheritdoc />
        public async Task ProcessAsync(Order order, CancellationToken cancellationToken)
        {
            _logger.LogDebug("Start processing the order {0}", order.Id);

            // Gets the stock keeping unit allocations of the order (items)
            Allocations allocations = new Allocations(await _stockKeepingUnitAllocationRepository.GetByOrderIdAsync(order.Id, cancellationToken));

            // Gets the stock keeping units
            StockKeepingUnits stockKeepingUnits = new StockKeepingUnits(await _stockKeepingUnitRepository.GetAllAsync(cancellationToken));

            // Process each order item
            List<OrderItem> orderItems = await _orderItemRepository.GetByOrderIdAsync(order.Id, cancellationToken);
            foreach (OrderItem orderItem in orderItems)
            {
                ProcessAsync(allocations, orderItem, stockKeepingUnits);
            }

            // Calculate the status of the order
            order.Status = CalculateStatus(order, orderItems);
            _logger.LogDebug("Status of the order {0} is: {1}", order.Id, order.Status);

            // Save the changes
            await _orderRepository.SaveAsync(cancellationToken);

            _logger.LogDebug("End processing the order {0}", order.Id);
        }

        /// <summary>
        /// Calculate the status of the order.
        /// </summary>
        /// <param name="order">The order.</param>
        /// <param name="orderItems">The order items.</param>
        /// <returns>The stauts of the order.</returns>
        private OrderStatus CalculateStatus(Order order, IEnumerable<OrderItem> orderItems)
        {
            _logger.LogDebug("Calculate the status of the order {0}", order.Id);

            OrderStatus status = order.Status;
            if (orderItems.All(orderItem => !orderItem.Status.HasFlag(OrderStatus.MaterialCheckRequired)))
            {
                status &= ~OrderStatus.MaterialCheckRequired;
            }

            if (orderItems.Any(orderItem => orderItem.Status.HasFlag(OrderStatus.Insufficient)))
            {
                status &= ~OrderStatus.Allocated;
                status |= OrderStatus.Insufficient;
            }

            return status;
        }

        /// <summary>
        /// Process the order item..
        /// </summary>
        /// <param name="allocations">The stock keeping unit allocations.</param>
        /// <param name="orderItem">The order item.</param>
        /// <param name="stockKeepingUnits">The stock keeping units.</param>
        private void ProcessAsync(Allocations allocations, OrderItem orderItem, StockKeepingUnits stockKeepingUnits)
        {
            if (!orderItem.Status.HasFlag(OrderStatus.MaterialCheckRequired))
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

                decimal newQuantity;
                if (stockKeepingUnit.Locked)
                {
                    newQuantity = 0;
                }
                else if (stockKeepingUnit.AvailableQuantity < 0)
                {
                    newQuantity = allocation.Quantity + stockKeepingUnit.AvailableQuantity;
                }
                else
                {
                    continue;
                }

                if (newQuantity <= 0)
                {
                    allocation.Status = StockKeepingUnitAllocationStatus.Deleted;
                    stockKeepingUnit.AvailableQuantity += allocation.Quantity;
                }
                else
                {
                    stockKeepingUnit.AvailableQuantity += (allocation.Quantity - newQuantity);
                    allocation.Quantity = newQuantity;
                }

                _stockKeepingUnitAllocationRepository.Update(allocation);
                _stockKeepingUnitRepository.Update(stockKeepingUnit);

                orderItem.Status &= ~OrderStatus.Allocated;
                orderItem.Status |= OrderStatus.Insufficient;
            }

            orderItem.Status &= ~OrderStatus.MaterialCheckRequired;
        }
    }
}
