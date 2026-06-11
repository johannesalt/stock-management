using StockManagement.Data.Models;

namespace StockManagement.Services.StockManagement
{
    public class StockKeepingUnits
    {
        /// <summary>
        /// The stock keeping units.
        /// </summary>
        private readonly List<StockKeepingUnit> _stockKeepingUnits = new List<StockKeepingUnit>();

        /// <summary>
        /// The stock keeping units by material Id.
        /// </summary>
        private Lazy<ILookup<int?, StockKeepingUnit>>? _stockKeepingUnitsByMaterialId;

        /// <summary>
        /// The stock keeping units by Id.
        /// </summary>
        private Lazy<Dictionary<int, StockKeepingUnit>>? _stockKeepingUnitsById;

        /// <summary>
        /// Initializes a new instance of the <see cref="StockKeepingUnits" /> class.
        /// </summary>
        public StockKeepingUnits()
        {
            InitDictionariesAndLookups();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="StockKeepingUnits" /> class.
        /// </summary>
        /// <param name="stockKeepingUnits">Stock keepint units to add.</param>
        public StockKeepingUnits(IEnumerable<StockKeepingUnit> stockKeepingUnits)
        {
            AddRange(stockKeepingUnits);
        }

        /// <summary>
        /// Gets the stock keeping units of all incomplete orders.
        /// </summary>
        public IReadOnlyCollection<StockKeepingUnit> Values => _stockKeepingUnits;

        /// <summary>
        /// Adds the specified stock keeping unit.
        /// </summary>
        /// <param name="stockKeepingUnit">The stock keeping unit to add.</param>
        public void Add(StockKeepingUnit stockKeepingUnit)
        {
            AddRange(stockKeepingUnit);
        }

        /// <summary>
        /// Adds the specified stock keeping units.
        /// </summary>
        /// <param name="stockKeepingUnit">The stock keeping units to add.</param>
        public void AddRange(params StockKeepingUnit[] stockKeepingUnit)
        {
            AddRange((IEnumerable<StockKeepingUnit>)stockKeepingUnit);
        }

        /// <summary>
        /// Adds the specified stock keeping units.
        /// </summary>
        /// <param name="stockKeepingUnits">The stock keeping units to add.</param>
        public void AddRange(IEnumerable<StockKeepingUnit> stockKeepingUnits)
        {
            _stockKeepingUnits.AddRange(stockKeepingUnits);
            InitDictionariesAndLookups();
        }

        /// <summary>
        /// Gets the stock keeping unit by Id.
        /// </summary>
        /// <param name="id">The Id.</param>
        /// <returns>The stock keeping unit.</returns>
        public StockKeepingUnit? GetById(int id)
        {
            if (_stockKeepingUnitsById == null)
            {
                return null;
            }

            return _stockKeepingUnitsById.Value.GetValueOrDefault(id);
        }

        /// <summary>
        /// Gets the stock keeping units by material Id.
        /// </summary>
        /// <param name="id">The material Id.</param>
        /// <returns>The stock keeping units.</returns>
        public IEnumerable<StockKeepingUnit> GetByMaterialId(int id)
        {
            if (_stockKeepingUnitsByMaterialId == null)
            {
                return new List<StockKeepingUnit>();
            }

            return _stockKeepingUnitsByMaterialId.Value[id];
        }

        /// <summary>
        /// Initialize the dictionaries and lookups.
        /// </summary>
        private void InitDictionariesAndLookups()
        {
            _stockKeepingUnitsById = new Lazy<Dictionary<int, StockKeepingUnit>>(() => Values.ToDictionary(sku => sku.Id), true);
            _stockKeepingUnitsByMaterialId = new Lazy<ILookup<int?, StockKeepingUnit>>(() => Values.ToLookup(sku => sku.MaterialId), true);
        }
    }
}
