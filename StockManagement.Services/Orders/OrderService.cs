using StockManagement.Data.Models;
using StockManagement.Data.Models.Enums;
using StockManagement.Repositories.Orders;

namespace StockManagement.Services.Orders
{
    public class OrderService : IOrderService
    {
        /// <summary>
        /// Used to add, retrieve and update orders.
        /// </summary>
        private readonly IOrderRepository _repository;

        /// <summary>
        /// Initializes a new instance of the <see cref="OrderService" /> class.
        /// </summary>
        /// <param name="repository">Used to add, retrieve and update orders.</param>
        public OrderService(IOrderRepository repository)
        {
            _repository = repository;
        }

        /// <inheritdoc />
        public async Task<Order> AddAsync(Order order, CancellationToken cancellationToken = default)
        {
            order.CreatedOn = DateTimeOffset.Now;
            order.ModifiedOn = DateTimeOffset.Now;
            order.Status = OrderStatus.Created;

            await _repository.AddAsync(order, cancellationToken);
            await _repository.SaveAsync(cancellationToken);
            return order;
        }

        /// <inheritdoc />
        public async Task<int> CountAsync(CancellationToken cancellationToken = default)
        {
            int count = await _repository.CountAsync(cancellationToken);
            return count;
        }

        /// <inheritdoc />
        public async Task<List<Order>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            List<Order> orders = await _repository.GetAllAsync(cancellationToken);
            return orders;
        }

        /// <inheritdoc />
        public async Task<List<Order>> GetAllAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
        {
            List<Order> orders = await _repository.GetAllAsync(pageNumber, pageSize, cancellationToken);
            return orders;
        }

        /// <inheritdoc />
        public async Task<Order?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            Order? order = await _repository.GetByIdAsync(id, cancellationToken);
            return order;
        }

        /// <inheritdoc />
        public async Task<List<Order>> GetByIdsAsync(IEnumerable<int> ids, CancellationToken cancellationToken = default)
        {
            List<Order> orders = await _repository.GetByIdsAsync(ids, cancellationToken);
            return orders;
        }

        /// <inheritdoc />
        public async Task EnforceReprocessingAsync(int id, CancellationToken cancellationToken = default)
        {
            Order? order = await GetByIdAsync(id, cancellationToken);
            if (order == null)
            {
                throw new EntityNotFoundException();
            }

            order.Status &= ~OrderStatus.Processed;
            order.Status |= OrderStatus.ReprocessingRequired;

            _repository.Update(order);

            await _repository.SaveAsync(cancellationToken);
        }

        /// <inheritdoc />
        public async Task UpdateAsync(Order order, CancellationToken cancellationToken)
        {
            Order? entity = await GetByIdAsync(order.Id, cancellationToken);
            if (entity == null)
            {
                throw new EntityNotFoundException();
            }

            entity.CompleteDeliveryRequired = order.CompleteDeliveryRequired;
            entity.CustomerId = order.CustomerId;
            entity.ModifiedOn = DateTimeOffset.Now;
            entity.Priority = order.Priority;

            entity.Status &= ~OrderStatus.Processed;
            entity.Status |= order.Status;
            entity.Status |= OrderStatus.ReprocessingRequired;

            _repository.Update(entity);

            await _repository.SaveAsync(cancellationToken);
        }
    }
}
