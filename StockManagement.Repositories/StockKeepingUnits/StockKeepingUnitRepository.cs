using Microsoft.EntityFrameworkCore;
using StockManagement.Data;
using StockManagement.Data.Models;

namespace StockManagement.Repositories.StockKeepingUnits
{
    public class StockKeepingUnitRepository : Repository<StockKeepingUnit>, IStockKeepingUnitRepository
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="StockKeepingUnitRepository" /> class.
        /// </summary>
        /// <param name="context">Used to access the underlying storage.</param>
        public StockKeepingUnitRepository(StockManagementContext context) : base(context)
        {
        }

        /// <inheritdoc />
        public async Task<List<StockKeepingUnit>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            List<StockKeepingUnit> stockKeepingUnits = await _context.StockKeepingUnits.ToListAsync(cancellationToken);
            return stockKeepingUnits;
        }

        /// <inheritdoc />
        public override async Task<StockKeepingUnit?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            StockKeepingUnit? stockKeepingUnit = await FindAsync(sku => sku.Id == id, cancellationToken);
            return stockKeepingUnit;
        }

        /// <inheritdoc />
        public async Task<List<StockKeepingUnit>> GetByIdsAsync(IEnumerable<int> ids, CancellationToken cancellationToken = default)
        {
            List<StockKeepingUnit> stockKeepingUnits = new List<StockKeepingUnit>();
            foreach (int[] chunk in ids.Chunk(100))
            {
                stockKeepingUnits.AddRange(await _context.StockKeepingUnits
                    .Where(stockKeepingUnit => ids.Contains(stockKeepingUnit.Id))
                    .ToListAsync(cancellationToken));
            }

            return stockKeepingUnits;
        }
    }
}
