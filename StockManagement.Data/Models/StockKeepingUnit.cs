namespace StockManagement.Data.Models
{
    public class StockKeepingUnit
    {
        /// <summary>
        /// Gets or sets the allocations.
        /// </summary>
        public List<StockKeepingUnitAllocation> Allocations { get; set; } = new List<StockKeepingUnitAllocation>();

        /// <summary>
        /// Gets or sets the available quantity.
        /// </summary>
        public decimal AvailableQuantity { get; set; }

        /// <summary>
        /// Gets or sets the stock keeping unit.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the stock keeping unit is locked or not.
        /// </summary>
        public bool Locked { get; set; }

        /// <summary>
        /// Gets or sets the material.
        /// </summary>
        public Material? Material { get; set; }

        /// <summary>
        /// Gets or sets the Id of the material.
        /// </summary>
        public int? MaterialId { get; set; }

        /// <summary>
        /// Gets or sets the quantity.
        /// </summary>
        public decimal Quantity { get; set; }
    }
}
