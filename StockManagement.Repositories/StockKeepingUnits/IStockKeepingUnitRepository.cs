using StockManagement.Data.Models;

namespace StockManagement.Repositories.StockKeepingUnits
{
    public interface IStockKeepingUnitRepository : IRepository<StockKeepingUnit>
    {
        /// <summary>
        /// Gets all stock keeping units.
        /// </summary>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns>All stock keeping units.</returns>
        Task<List<StockKeepingUnit>> GetAllAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets the stock keeping units by Ids.
        /// </summary>
        /// <param name="ids">Ids of the stock keeping units.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns>All stock keeping units.</returns>
        Task<List<StockKeepingUnit>> GetByIdsAsync(IEnumerable<int> ids, CancellationToken cancellationToken = default);
    }
}
