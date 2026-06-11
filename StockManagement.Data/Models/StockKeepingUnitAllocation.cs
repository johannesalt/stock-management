using StockManagement.Data.Models.Enums;

namespace StockManagement.Data.Models
{
    public class StockKeepingUnitAllocation
    {
        /// <summary>
        /// Gets or sets the creation date.
        /// </summary>
        public DateTimeOffset CreatedOn { get; set; }

        /// <summary>
        /// Gets or sets the Id of the stock keeping unit allocation.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the Id of the order.
        /// </summary>
        public int OrderId { get; set; }

        /// <summary>
        /// Gets or sets the order item.
        /// </summary>
        public OrderItem? OrderItem { get; set; }

        /// <summary>
        /// Gets or sets the order item Id.
        /// </summary>
        public int OrderItemNumber { get; set; }

        /// <summary>
        /// Gets or sets the allocated quantity.
        /// </summary>
        public decimal Quantity { get; set; }

        /// <summary>
        /// Gets or sets the status of the stock keeping unit allocation.
        /// </summary>
        public StockKeepingUnitAllocationStatus Status { get; set; }

        /// <summary>
        /// Gets or sets the stock keeping unit.
        /// </summary>
        public StockKeepingUnit? StockKeepingUnit { get; set; }

        /// <summary>
        /// Gets or sets the Id of the stock keeping unit.
        /// </summary>
        public int StockKeepingUnitId { get; set; }
    }
}
