using StockManagement.Data.Models;
using StockManagement.Data.Models.Enums;
using StockManagement.Repositories.OrderItems;
using StockManagement.Services.Orders;

namespace StockManagement.Services.OrderItems
{
    public class OrderItemService : IOrderItemService
    {
        /// <summary>
        /// Used to add, retrieve and update order items.
        /// </summary>
        private readonly IOrderItemRepository _repository;

        /// <summary>
        /// Used to update the orders.
        /// </summary>
        private readonly IOrderService _orderService;

        /// <summary>
        /// Initializes a new instance of the <see cref="OrderItemService" /> class.
        /// </summary>
        /// <param name="orderItemRepository">Used to add, retrieve and update order items.</param>
        /// <param name="orderService">Used to update the orders.</param>
        public OrderItemService(IOrderItemRepository orderItemRepository, IOrderService orderService)
        {
            _repository = orderItemRepository;
            _orderService = orderService;
        }

        /// <inheritdoc />
        public async Task<OrderItem> AddAsync(OrderItem orderItem, CancellationToken cancellationToken = default)
        {
            Order? order = await _orderService.GetByIdAsync(orderItem.OrderId, cancellationToken);
            if (order == null)
            {
                throw new EntityNotFoundException();
            }

            if (order.Status.HasFlag(OrderStatus.Canceled))
            {
                throw new InvalidOperationException();
            }

            orderItem.CreatedOn = DateTimeOffset.Now;
            orderItem.ModifiedOn = DateTimeOffset.Now;
            orderItem.OrderId = order.Id;
            orderItem.Status = OrderStatus.Created;

            await _repository.AddAsync(orderItem, cancellationToken);
            await _orderService.EnforceReprocessingAsync(orderItem.OrderId, cancellationToken);

            return orderItem;
        }

        /// <inheritdoc />
        public async Task<int> CountByOrderIdAsync(int orderId, CancellationToken cancellationToken = default)
        {
            int count = await _repository.CountByOrderIdAsync(orderId, cancellationToken);
            return count;
        }

        /// <inheritdoc />
        public async Task<OrderItem?> GetByIdAsync(OrderItemId id, CancellationToken cancellationToken)
        {
            OrderItem? orderItem = await _repository.GetByIdAsync(id, cancellationToken);
            return orderItem;
        }

        /// <inheritdoc />
        public async Task<List<OrderItem>> GetByIdsAsync(IEnumerable<OrderItemId> ids, CancellationToken cancellationToken = default)
        {
            List<OrderItem> orderItems = await _repository.GetByIdsAsync(ids, cancellationToken);
            return orderItems;
        }

        /// <inheritdoc />
        public async Task<List<OrderItem>> GetByOrderIdAsync(int orderId, int pageNumber, int pageSize, CancellationToken cancellationToken = default)
        {
            List<OrderItem> orderItems = await _repository.GetByOrderIdAsync(orderId, pageNumber, pageSize, cancellationToken);
            return orderItems;
        }
    }
}
