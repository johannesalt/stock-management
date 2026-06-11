using Microsoft.EntityFrameworkCore;
using StockManagement.Data;
using StockManagement.Data.Models;
using StockManagement.Data.Models.Enums;

namespace StockManagement.Repositories.Orders
{
    public class OrderRepository : Repository<Order>, IOrderRepository
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="OrderRepository" /> class.
        /// </summary>
        /// <param name="context">Used to access the underlying storage.</param>
        public OrderRepository(StockManagementContext context) : base(context)
        {
        }

        /// <inheritdoc />
        public async Task<int> CountAsync(CancellationToken cancellationToken = default)
        {
            int count = await _context.Orders.CountAsync(cancellationToken);
            return count;
        }

        /// <inheritdoc />
        public async Task<List<Order>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            List<Order> orders = await _context.Orders.ToListAsync(cancellationToken);
            return orders;
        }

        /// <inheritdoc />
        public async Task<List<Order>> GetAllAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
        {
            List<Order> orders = await _context.Orders
                .OrderBy(order => order.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);
            return orders;
        }

        /// <inheritdoc />
        public override async Task<Order?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            Order? order = await _context.Orders.SingleOrDefaultAsync(order => order.Id == id, cancellationToken);
            return order;
        }

        /// <inheritdoc />
        public async Task<List<Order>> GetByIdsAsync(IEnumerable<int> ids, CancellationToken cancellationToken = default)
        {
            List<Order> orders = new List<Order>();
            foreach (int[] chunk in ids.Chunk(100))
            {
                orders.AddRange(await _context.Orders
                    .Where(order => chunk.Contains(order.Id))
                    .ToListAsync(cancellationToken));
            }

            return orders;
        }

        /// <inheritdoc />
        public async Task<Order?> GetNextOrderAsync(CancellationToken cancellationToken = default)
        {
            Order? order = await _context.Orders
                .Where(order => !order.Status.HasFlag(OrderStatus.Processed))
                .OrderByDescending(order => order.Priority)
                .ThenBy(order => order.CreatedOn)
                .FirstOrDefaultAsync(cancellationToken);
            return order;
        }

        /// <inheritdoc />
        public async Task<Order?> GetNextMaterialCheckRequiredAsync(CancellationToken cancellationToken = default)
        {
            Order? order = await _context.Orders
                .Where(order => order.Status.HasFlag(OrderStatus.MaterialCheckRequired))
                .OrderBy(order => order.Priority)
                .ThenByDescending(order => order.CreatedOn)
                .FirstOrDefaultAsync(cancellationToken);
            return order;
        }

        /// <inheritdoc />
        public async Task<List<Order>> GetNeitherCanceledNorDeliveredByIdsAsync(IEnumerable<int> ids, CancellationToken cancellationToken = default)
        {
            List<Order> orders = new List<Order>();
            foreach (int[] chunk in ids.Chunk(100))
            {
                orders.AddRange(await _context.Orders
                    .Where(order => chunk.Contains(order.Id))
                    .Where(order => !order.Status.HasFlag(OrderStatus.Canceled))
                    .Where(order => !order.Status.HasFlag(OrderStatus.Delivered))
                    .ToListAsync(cancellationToken));
            }

            return orders;
        }
    }
}