using StockManagement.Data.Models;
using StockManagement.Data.Models.Enums;
using StockManagement.Repositories.OrderItems;
using StockManagement.Repositories.StockKeepingUnitAllocations;
using StockManagement.Repositories.StockKeepingUnits;
using StockManagement.Services.Orders;
using StockManagement.Services.StockManagement;

namespace StockManagement.Services.OrderItems
{
    public class OrderItemCancellationService : IOrderItemCancellationService
    {
        /// <summary>
        /// Used to retrieve the order items.
        /// </summary>
        private readonly IOrderItemRepository _orderItemRepository;

        /// <summary>
        /// Used to enforce reprocessing of the order.
        /// </summary>
        private readonly IOrderService _orderService;

        /// <summary>
        /// Used to retrieve the stock keeping unit allocations.
        /// </summary>
        private readonly IStockKeepingUnitAllocationRepository _stockKeepingUnitAllocationRepository;

        /// <summary>
        /// Used to retrieve the stock keeping units.
        /// </summary>
        private readonly IStockKeepingUnitRepository _stockKeepingUnitRepository;

        /// <summary>
        /// Initializes a new instance of the <see cref="OrderItemCancellationService" /> class.
        /// </summary>
        /// <param name="orderItemRepository">Used to retrieve the order items.</param>
        /// <param name="orderSerivce">Used to enforce reprocessing of the order.</param>
        /// <param name="stockKeepingUnitAllocationRepository">Used to retrieve the stock keeping unit allocations.</param>
        /// <param name="stockKeepingUnitRepository">Used to retrieve the stock keeping units.</param>
        public OrderItemCancellationService(
            IOrderItemRepository orderItemRepository,
            IOrderService orderSerivce,
            IStockKeepingUnitAllocationRepository stockKeepingUnitAllocationRepository,
            IStockKeepingUnitRepository stockKeepingUnitRepository)
        {
            _orderItemRepository = orderItemRepository;
            _orderService = orderSerivce;
            _stockKeepingUnitAllocationRepository = stockKeepingUnitAllocationRepository;
            _stockKeepingUnitRepository = stockKeepingUnitRepository;
        }

        /// <inheritdoc />
        public void Cancel(Allocations allocations, OrderItem orderItem, StockManagement.StockKeepingUnits stockKeepingUnits)
        {
            foreach (StockKeepingUnitAllocation allocation in allocations.GetByOrderItemId(orderItem))
            {
                Remove(allocation, stockKeepingUnits);
            }

            orderItem.ModifiedOn = DateTimeOffset.Now;
            orderItem.Status = OrderStatus.Canceled | OrderStatus.Processed;
            _orderItemRepository.Update(orderItem);
        }

        /// <inheritdoc />
        public async Task CancelAsync(OrderItemId id, CancellationToken cancellationToken = default)
        {
            OrderItem? orderItem = await _orderItemRepository.GetByIdAsync(id, cancellationToken);
            if (orderItem == null)
            {
                throw new EntityNotFoundException();
            }

            await CancelAsync(orderItem, cancellationToken);
        }

        /// <inheritdoc />
        public async Task CancelAsync(OrderItem item, CancellationToken cancellationToken = default)
        {
            if (item.Status.HasFlag(OrderStatus.Canceled))
            {
                return;
            }

            // Gets the stock keeping unit allocations of the order (items)
            Allocations allocations = new Allocations(await _stockKeepingUnitAllocationRepository.GetByOrderItemIdAsync(item, cancellationToken));

            // Gets the stock keeping units
            int[] ids = allocations.Values
                .Select(allocation => allocation.StockKeepingUnitId)
                .Distinct()
                .ToArray();
            StockManagement.StockKeepingUnits stockKeepingUnits = new StockManagement.StockKeepingUnits(await _stockKeepingUnitRepository.GetByIdsAsync(ids, cancellationToken));

            // Cancel the order item
            Cancel(allocations, item, stockKeepingUnits);

            // Enforcing reprocessing of order
            await _orderService.EnforceReprocessingAsync(item.OrderId, cancellationToken);
        }

        /// <summary>
        /// Remove the stock keeping unit allocation.
        /// </summary>
        /// <param name="allocation">The stock keeping unit allocation to delete.</param>
        /// <param name="stockKeepingUnits">The stock keeping units.</param>
        private void Remove(StockKeepingUnitAllocation allocation, StockManagement.StockKeepingUnits stockKeepingUnits)
        {
            if (allocation.Status != StockKeepingUnitAllocationStatus.Allocated)
            {
                return;
            }

            allocation.Status = StockKeepingUnitAllocationStatus.Deleted;
            _stockKeepingUnitAllocationRepository.Update(allocation);

            StockKeepingUnit? stockKeepingUnit = stockKeepingUnits.GetById(allocation.StockKeepingUnitId);
            if (stockKeepingUnit != null)
            {
                stockKeepingUnit.AvailableQuantity += allocation.Quantity;
                _stockKeepingUnitRepository.Update(stockKeepingUnit);
            }
        }
    }
}
