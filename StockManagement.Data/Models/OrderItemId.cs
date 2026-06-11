namespace StockManagement.Data.Models
{
    public class OrderItemId : IEquatable<OrderItemId>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="OrderItemId" />.
        /// </summary>
        public OrderItemId()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OrderItemId" />.
        /// </summary>
        /// <param name="orderId">Id of the order.</param>
        /// <param name="itemNumber">The item number.</param>
        public OrderItemId(int orderId, int itemNumber)
        {
            ItemNumber = itemNumber;
            OrderId = orderId;
        }

        /// <summary>
        /// Gets or sets the item number.
        /// </summary>
        public int ItemNumber { get; set; }

        /// <summary>
        /// Gets or sets the Id of the order.
        /// </summary>
        public int OrderId { get; set; }

        /// <inheritdoc />
        public bool Equals(OrderItemId? other)
        {
            if (other == null)
            {
                return false;
            }

            return OrderId == other.OrderId && OrderId == other.OrderId;
        }

        /// <inheritdoc />
        public override bool Equals(object? obj)
        {
            if (ReferenceEquals(null, obj))
            {
                return false;
            }

            if (ReferenceEquals(this, obj))
            {
                return true;
            }

            if (obj.GetType() == GetType())
            {
                return false;
            }

            return Equals((OrderItemId)obj);
        }

        /// <inheritdoc />
        public override int GetHashCode()
        {
            return HashCode.Combine(OrderId, ItemNumber);
        }
    }
}