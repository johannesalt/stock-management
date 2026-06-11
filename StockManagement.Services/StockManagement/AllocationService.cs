using Microsoft.Extensions.Logging;
using StockManagement.Data.Models;
using StockManagement.Data.Models.Enums;
using StockManagement.Repositories.OrderItems;
using StockManagement.Repositories.Orders;
using StockManagement.Repositories.StockKeepingUnitAllocations;
using StockManagement.Repositories.StockKeepingUnits;

namespace StockManagement.Services.StockManagement
{
    public class AllocationService : IAllocationService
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
        /// Initializes a new instance of the <see cref="StockAllocation" /> class.
        /// </summary>
        /// <param name="logger">Used to perform logging.</param>
        /// <param name="orderItemRepository">Used to retrieve the order items.</param>
        /// <param name="orderRepository">Used to retrieve and update the orders.</param>
        /// <param name="stockKeepingUnitAllocationRepository">Used to retrieve the stock keeping unit allocations.</param>
        /// <param name="stockKeepingUnitRepository">Used to retrieve the stock keeping units.</param>
        public AllocationService(
            ILogger<AllocationService> logger,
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
                await ProcessAsync(allocations, order, orderItem, stockKeepingUnits, cancellationToken);
            }

            // Calculate the status of the order
            order.Status = CalculateStatus(allocations, order, orderItems);
            _logger.LogDebug("Status of the order {0} is: {1}", order.Id, order.Status);

            // Check whether complete delivery is required
            if (order.CompleteDeliveryRequired && order.Status.HasFlag(OrderStatus.Insufficient))
            {
                Func<OrderItem, OrderStatus> func = (OrderItem orderItem) =>
                {
                    if (orderItem.Status.HasFlag(OrderStatus.Canceled))
                    {
                        return OrderStatus.Canceled | OrderStatus.Processed;
                    }

                    return OrderStatus.Insufficient | OrderStatus.Processed;
                };
                await UpdateStatusOfOrderItemsAsync(orderItems, func, cancellationToken);
            }
            else
            {
                await AddNewAllocationsAsync(allocations, cancellationToken);
                await UpdateAvailableQuantityAsync(allocations, stockKeepingUnits, cancellationToken);
                await UpdateStatusOfOrderItemsAsync(orderItems, (orderItem) => CalculateStatus(allocations, order, orderItem), cancellationToken);
            }

            // Save the changes
            await _orderRepository.SaveAsync(cancellationToken);

            _logger.LogDebug("End processing the order {0}", order.Id);
        }

        /// <summary>
        /// Adds the new stock keeping unit allocations.
        /// </summary>
        /// <param name="allocations">All stock keeping unit allocations.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        private async Task AddNewAllocationsAsync(Allocations allocations, CancellationToken cancellationToken = default)
        {
            foreach (StockKeepingUnitAllocation allocation in allocations.Values)
            {
                if (allocation.Id == 0)
                {
                    await _stockKeepingUnitAllocationRepository.AddAsync(allocation, cancellationToken);
                }
            }
        }

        /// <summary>
        /// Update the available quantities.
        /// </summary>
        /// <param name="allocations">All stock keeping unit allocations.</param>
        /// <param name="stockKeepingUnits">Stock keeping units.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        private async Task UpdateAvailableQuantityAsync(Allocations allocations, StockKeepingUnits stockKeepingUnits, CancellationToken cancellationToken = default)
        {
            foreach (StockKeepingUnit stockKeepingUnit in stockKeepingUnits.Values)
            {
                decimal available = GetAvailableQuantity(allocations, stockKeepingUnit);
                if (available == stockKeepingUnit.AvailableQuantity)
                {
                    continue;
                }

                stockKeepingUnit.AvailableQuantity = available;
                _stockKeepingUnitRepository.Update(stockKeepingUnit);
            }
        }

        /// <summary>
        /// Update teh status of all order items.
        /// </summary>
        /// <param name="orderItems">The order items.</param>
        /// <param name="statusFunc">A function to return the status of the order item.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        private async Task UpdateStatusOfOrderItemsAsync(IEnumerable<OrderItem> orderItems, Func<OrderItem, OrderStatus> statusFunc, CancellationToken cancellationToken = default)
        {
            foreach (OrderItem orderItem in orderItems)
            {
                OrderStatus status = statusFunc(orderItem);
                if (orderItem.Status == status)
                {
                    continue;
                }

                orderItem.Status = status;
                _orderItemRepository.Update(orderItem);
            }
        }

        /// <summary>
        /// Calculate the status of the order.
        /// </summary>
        /// <param name="order">The order.</param>
        /// <param name="orderItems">The order items.</param>
        /// <returns>The status of the order.</returns>
        private OrderStatus CalculateStatus(Allocations allocations, Order order, IEnumerable<OrderItem> orderItems)
        {
            _logger.LogDebug("Calculate the status of the order {0}", order.Id);

            if (order.Status.HasFlag(OrderStatus.Canceled))
            {
                return OrderStatus.Canceled | OrderStatus.Processed;
            }

            if (order.Status.HasFlag(OrderStatus.Delivered))
            {
                return OrderStatus.Delivered | OrderStatus.Processed;
            }

            if (!orderItems.Any())
            {
                return OrderStatus.Created | OrderStatus.Processed;
            }

            if (orderItems
                .Select(item => CalculateStatus(allocations, order, item))
                .All(status => status.HasFlag(OrderStatus.Canceled) || status.HasFlag(OrderStatus.Allocated)))
            {
                return OrderStatus.Allocated | OrderStatus.Processed;
            }

            return OrderStatus.Insufficient | OrderStatus.Processed;
        }

        /// <summary>
        /// Calculate the status of the order item.
        /// </summary>
        /// <param name="allocations">The stock keeping unit allocations.</param>
        /// <param name="order">The order.</param>
        /// <param name="orderItem">The order item.</param>
        /// <returns>Status of the order item.</returns>
        private OrderStatus CalculateStatus(Allocations allocations, Order order, OrderItem orderItem)
        {
            _logger.LogDebug("Calculate the status of the order item {0} {1}", orderItem.OrderId, orderItem.ItemNumber);

            if (order.Status.HasFlag(OrderStatus.Canceled) || orderItem.Status.HasFlag(OrderStatus.Canceled))
            {
                return OrderStatus.Canceled | OrderStatus.Processed;
            }

            if (order.Status.HasFlag(OrderStatus.Delivered) || orderItem.Status.HasFlag(OrderStatus.Delivered))
            {
                return OrderStatus.Delivered | OrderStatus.Processed;
            }

            decimal openQuantity = GetOpenQuantity(allocations, orderItem);
            if (openQuantity <= 0)
            {
                return OrderStatus.Allocated | OrderStatus.Processed;
            }
            else
            {
                return OrderStatus.Insufficient | OrderStatus.Processed;
            }
        }

        /// <summary>
        /// Process the order item.
        /// </summary>
        /// <param name="allocations">The stock keeping unit allocations.</param>
        /// <param name="order">The order.</param>
        /// <param name="orderItem">The order item.</param>
        /// <param name="stockKeepingUnits">The stock keeping units.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns>A task object represent the operation.</returns>
        private async Task ProcessAsync(Allocations allocations, Order order, OrderItem orderItem, StockKeepingUnits stockKeepingUnits, CancellationToken cancellationToken)
        {
            if (order.Status.HasFlag(OrderStatus.Canceled) || orderItem.Status.HasFlag(OrderStatus.Canceled))
            {
                return;
            }

            if (order.Status.HasFlag(OrderStatus.Delivered) || orderItem.Status.HasFlag(OrderStatus.Delivered))
            {
                return;
            }

            await AllocateAsync(allocations, orderItem, stockKeepingUnits, cancellationToken);
        }

        /// <summary>
        /// Allocate the material for the given order item.
        /// </summary>
        /// <param name="allocations">The stock keeping unit allocations.</param>
        /// <param name="orderItem">The order item.</param>
        /// <param name="stockKeepingUnits">The stock keeping units.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns>A task object represent the operation.</returns>
        private async Task AllocateAsync(Allocations allocations, OrderItem orderItem, StockKeepingUnits stockKeepingUnits, CancellationToken cancellationToken)
        {
            decimal openQuantity = GetOpenQuantity(allocations, orderItem);
            foreach (StockKeepingUnit stockKeepingUnit in stockKeepingUnits.GetByMaterialId(orderItem.MaterialId))
            {
                if (stockKeepingUnit.Locked)
                {
                    continue;
                }

                if (openQuantity <= 0)
                {
                    continue;
                }

                decimal available = GetAvailableQuantity(allocations, stockKeepingUnit);
                if (available <= 0)
                {
                    continue;
                }

                StockKeepingUnitAllocation allocation = new StockKeepingUnitAllocation
                {
                    CreatedOn = DateTimeOffset.UtcNow,
                    OrderId = orderItem.OrderId,
                    OrderItemNumber = orderItem.ItemNumber,
                    Quantity = Math.Min(available, openQuantity),
                    Status = StockKeepingUnitAllocationStatus.Allocated,
                    StockKeepingUnitId = stockKeepingUnit.Id
                };
                allocations.Add(allocation);

                openQuantity -= allocation.Quantity;
            }
        }

        /// <summary>
        /// Gets the available quantity of the given stock keeping unit.
        /// </summary>
        /// <param name="allocations">All stock keeping unit allocations.</param>
        /// <param name="stockKeepingUnit">Stock keeping unit.</param>
        /// <returns>The available quantity.</returns>
        private decimal GetAvailableQuantity(Allocations allocations, StockKeepingUnit stockKeepingUnit)
        {
            return stockKeepingUnit.AvailableQuantity - allocations.GetByStockKeepingUnitId(stockKeepingUnit.Id)
                .Where(stockKeepingUnit => stockKeepingUnit.Id == 0)
                .Select(stockKeepingUnit => stockKeepingUnit.Quantity)
                .DefaultIfEmpty(0)
                .Sum(); ;
        }

        /// <summary>
        /// Gets the open quantity of the given order item.
        /// </summary>
        /// <param name="allocations">The stock keeping unit allocations.</param>
        /// <param name="orderItem">The order item.</param>
        /// <returns>Open quantity.</returns>
        private decimal GetOpenQuantity(Allocations allocations, OrderItem orderItem)
        {
            decimal allocated = allocations.GetByOrderItemId(orderItem)
                .Where(allocation => allocation.Status == StockKeepingUnitAllocationStatus.Allocated)
                .Select(allocation => allocation.Quantity)
                .DefaultIfEmpty(0)
                .Sum();
            return orderItem.Quantity - allocated;
        }
    }
}
