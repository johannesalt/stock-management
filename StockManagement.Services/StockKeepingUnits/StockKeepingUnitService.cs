using StockManagement.Data.Models;
using StockManagement.Repositories.StockKeepingUnits;

namespace StockManagement.Services.StockKeepingUnits
{
    public class StockKeepingUnitService : IStockKeepingUnitService
    {
        /// <summary>
        /// Used to add, retrieve and update stock keeping units.
        /// </summary>
        private readonly IStockKeepingUnitRepository _repository;

        /// <summary>
        /// Initializes a new instance of the <see cref="StockKeepingUnitService" /> class.
        /// </summary>
        /// <param name="repository">Used to add, retrieve and update stock keeping units.</param>
        public StockKeepingUnitService(IStockKeepingUnitRepository repository)
        {
            _repository = repository;
        }

        /// <inheritdoc />
        public async Task AddAsync(StockKeepingUnit stockKeepingUnit, CancellationToken cancellationToken = default)
        {
            await _repository.AddAsync(stockKeepingUnit, cancellationToken);
            await _repository.SaveAsync(cancellationToken);
        }

        /// <inheritdoc />
        public async Task<List<StockKeepingUnit>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            List<StockKeepingUnit> stockKeepingUnits = await _repository.GetAllAsync(cancellationToken);
            return stockKeepingUnits;
        }

        /// <inheritdoc />
        public async Task<StockKeepingUnit?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            StockKeepingUnit? stockKeepingUnit = await _repository.GetByIdAsync(id, cancellationToken);
            return stockKeepingUnit;
        }

        /// <inheritdoc />
        public async Task UpdateAsync(StockKeepingUnit stockKeepingUnit, CancellationToken cancellationToken = default)
        {
            StockKeepingUnit? entity = await _repository.GetByIdAsync(stockKeepingUnit.Id, cancellationToken);
            if (entity == null)
            {
                throw new EntityNotFoundException();
            }

            entity.AvailableQuantity = entity.AvailableQuantity + (stockKeepingUnit.Quantity - entity.Quantity);
            entity.Locked = stockKeepingUnit.Locked;
            entity.MaterialId = stockKeepingUnit.MaterialId;
            entity.Quantity = stockKeepingUnit.Quantity;

            _repository.Update(entity);

            await _repository.SaveAsync(cancellationToken);
        }
    }
}
