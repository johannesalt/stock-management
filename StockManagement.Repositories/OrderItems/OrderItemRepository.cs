using Microsoft.EntityFrameworkCore;
using StockManagement.Data;
using StockManagement.Data.Models;
using StockManagement.Data.Models.Enums;
using System.Linq.Expressions;

namespace StockManagement.Repositories.OrderItems
{
    public class OrderItemRepository : Repository<OrderItem>, IOrderItemRepository
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="OrderItemRepository" /> class.
        /// </summary>
        /// <param name="context">Used to access the underlying storage.</param>
        public OrderItemRepository(StockManagementContext context) : base(context)
        {
        }

        /// <inheritdoc />
        public async Task<int> CountByOrderIdAsync(int orderId, CancellationToken cancellationToken = default)
        {
            int count = await _context.OrderItems
                .Where(orderItem => orderItem.OrderId == orderId)
                .CountAsync(cancellationToken);
            return count;
        }

        /// <inheritdoc />
        public override async Task<OrderItem?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            throw new NotSupportedException();
        }

        /// <inheritdoc />
        public async Task<OrderItem?> GetByIdAsync(OrderItemId id, CancellationToken cancellationToken = default)
        {
            OrderItem? orderItem = await _context.OrderItems.SingleOrDefaultAsync(item => item.OrderId == id.OrderId && item.ItemNumber == id.ItemNumber, cancellationToken);
            return orderItem;
        }

        /// <inheritdoc />
        public async Task<List<OrderItem>> GetByIdsAsync(IEnumerable<OrderItemId> ids, CancellationToken cancellationToken = default)
        {
            ExpressionBuilder builder = new ExpressionBuilder();

            foreach (var id in ids.Select(id => id.OrderId))
            {
                Expression<Func<OrderItem, bool>> test = x => x.OrderId == id;
            }

            List<OrderItem> orderItems = new List<OrderItem>();
            foreach (OrderItemId[] chunk in ids.Chunk(100))
            {
                IGrouping<int, int>[] groupedByOrderId = chunk
                    .GroupBy(id => id.OrderId, id => id.ItemNumber)
                    .ToArray();

                // Create the linq expression
                ParameterExpression parameter = builder.Parameter<OrderItem>();
                MemberExpression orderId = builder.Property(parameter, nameof(OrderItemId.OrderId));
                MemberExpression itemNumber = builder.Property(parameter, nameof(OrderItemId.ItemNumber));

                // Create the expression
                Expression? expression = groupedByOrderId
                    .Select(@group => builder.And(builder.Equals(orderId, group.Key), builder.Contains(itemNumber, group)))
                    .Aggregate((Expression?)null, (a, b) => a == null ? b : builder.Or(a, b));
                if (expression == null)
                {
                    continue;
                }

                orderItems.AddRange(await _context.OrderItems
                    .Where(Expression.Lambda<Func<OrderItem, bool>>(expression, parameter))
                    .ToListAsync());
            }

            return orderItems;
        }

        /// <inheritdoc />
        public async Task<List<OrderItem>> GetNeitherCanceledNorDeliveredByMaterialIdAsync(int materialId, CancellationToken cancellationToken = default)
        {
            List<OrderItem> orderItems = await _context.OrderItems
                .Where(orderItem => orderItem.MaterialId == materialId)
                .Where(orderItem => !orderItem.Status.HasFlag(OrderStatus.Canceled))
                .Where(orderItem => !orderItem.Status.HasFlag(OrderStatus.Delivered))
                .ToListAsync(cancellationToken);
            return orderItems;
        }

        /// <inheritdoc />
        public async Task<List<OrderItem>> GetByOrderIdAsync(int orderId, CancellationToken cancellationToken = default)
        {
            List<OrderItem> orderItems = await _context.OrderItems
                .Where(orderItem => orderItem.OrderId == orderId)
                .ToListAsync(cancellationToken);
            return orderItems;
        }

        /// <inheritdoc />
        public async Task<List<OrderItem>> GetByOrderIdAsync(int orderId, int pageNumber, int pageSize, CancellationToken cancellationToken = default)
        {
            List<OrderItem> orderItems = await _context.OrderItems
                .Where(orderItem => orderItem.OrderId == orderId)
                .OrderBy(orderItem => orderItem.ItemNumber)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);
            return orderItems;
        }

        private class ExpressionBuilder
        {
            public Expression And(Expression expression1, Expression expression2)
            {
                return Expression.AndAlso(expression1, expression2);
            }

            public Expression Contains<TValue>(MemberExpression memberExpression, IEnumerable<TValue> values)
            {
                Expression constantValueExpression = Expression.Constant(values, typeof(IEnumerable<TValue>));
                return Expression.Call(typeof(Enumerable), nameof(Enumerable.Contains), [typeof(TValue)], constantValueExpression, memberExpression);
            }

            public Expression Equals<TValue>(MemberExpression memberExpression, TValue value)
            {
                Expression constantValueExpression = Expression.Constant(value, typeof(TValue));
                return Expression.Equal(memberExpression, constantValueExpression);
            }

            public Expression Or(Expression expression1, Expression expression2)
            {
                return Expression.OrElse(expression1, expression2);
            }

            public ParameterExpression Parameter<TValue>(string? name = null)
            {
                Type type = typeof(TValue);
                if (string.IsNullOrEmpty(name))
                {
                    return Expression.Parameter(type, type.Name);
                }

                return Expression.Parameter(type, name);
            }

            public MemberExpression Property(ParameterExpression parameterExpression, string name)
            {
                return Expression.Property(parameterExpression, name);
            }
        }

    }
}