using StockManagement.Data.Models.Enums;

namespace StockManagement.Data.Models
{
    public class OrderItem : OrderItemId
    {
        /// <summary>
        /// Gets or sets the creation date.
        /// </summary>
        public DateTimeOffset CreatedOn { get; set; }

        /// <summary>
        /// Gets or sets the material.
        /// </summary>
        public Material? Material { get; set; }

        /// <summary>
        /// Gets or sets the Id of the material.
        /// </summary>
        public int MaterialId { get; set; }

        /// <summary>
        /// Gets or sets the modified date.
        /// </summary>
        public DateTimeOffset ModifiedOn { get; set; }

        /// <summary>
        /// Gets or sets the order.
        /// </summary>
        public Order? Order { get; set; }

        /// <summary>
        /// Gets or sets the order quantity.
        /// </summary>
        public decimal Quantity { get; set; }

        /// <summary>
        /// Gets or sets the status of the order item.
        /// </summary>
        public OrderStatus Status { get; set; }
    }
}