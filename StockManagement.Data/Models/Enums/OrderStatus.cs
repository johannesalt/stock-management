namespace StockManagement.Data.Models.Enums
{
    [Flags]
    public enum OrderStatus
    {
        /// <summary>
        /// The order has not been processed yet.
        /// </summary>
        Created = 0,

        /// <summary>
        /// The order has been canceled by the user.
        /// </summary>
        Canceled = 1,

        /// <summary>
        /// The warehouse stock is allocated.
        /// </summary>
        Allocated = 2,

        /// <summary>
        /// The order has been processed by the system.
        /// </summary>
        Processed = 4,

        /// <summary>
        /// The warehouse stock is partial allocated. BUT the warehouse doesn't have enough material available to fulfill the order.
        /// </summary>
        Insufficient = 8,

        /// <summary>
        /// The order must be processed again.
        /// </summary>
        ReprocessingRequired = 16,

        /// <summary>
        /// The order has been removed from the warehouse stock and delivered.
        /// </summary>
        Delivered = 32,

        /// <summary>
        /// Needs to check whether enough material is available to fullfil the order (item).
        /// </summary>
        MaterialCheckRequired = 64
    }
}