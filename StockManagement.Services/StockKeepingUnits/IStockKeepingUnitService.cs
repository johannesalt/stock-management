using StockManagement.Data.Models;

namespace StockManagement.Services.StockKeepingUnits
{
    public interface IStockKeepingUnitService
    {
        /// <summary>
        /// Adds the stock keeping unit.
        /// </summary>
        /// <param name="stockKeepingUnit">The stock keeping unit to add.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        Task AddAsync(StockKeepingUnit stockKeepingUnit, CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets the stock keeping units.
        /// </summary>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns>The stock keeping unit.</returns>
        Task<StockKeepingUnit?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets all stock keeping units.
        /// </summary>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns>The stock keeping units.</returns>
        Task<List<StockKeepingUnit>> GetAllAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Updates the stock keeping unit.
        /// </summary>
        /// <param name="stockKeepingUnit">The stock keeping unit to update.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns>A task object represent the operation.</returns>
        Task UpdateAsync(StockKeepingUnit stockKeepingUnit, CancellationToken cancellationToken = default);
    }
}
