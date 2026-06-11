using StockManagement.Data.Models.Enums;

namespace StockManagement.Data.Models
{
    public class Order
    {
        /// <summary>
        /// Gets or sets the creation date.
        /// </summary>
        public DateTimeOffset CreatedOn { get; set; }

        /// <summary>
        /// Gets or sets the customer.
        /// </summary>
        public Customer? Customer { get; set; }

        /// <summary>
        /// Gets or sets the Id of the customer.
        /// </summary>
        public int CustomerId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether complete delivery is required.
        /// </summary>
        public bool CompleteDeliveryRequired { get; set; }

        /// <summary>
        /// Gets or sets the order Id.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the order items.
        /// </summary>
        public List<OrderItem> Items { get; set; } = new List<OrderItem>();

        /// <summary>
        /// Gets or sets the modified date.
        /// </summary>
        public DateTimeOffset ModifiedOn { get; set; }

        /// <summary>
        /// Gets or sets the priority.
        /// </summary>
        public Priority Priority { get; set; }

        /// <summary>
        /// Gets or sets the status of the order.
        /// </summary>
        public OrderStatus Status { get; set; }
    }
}