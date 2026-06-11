using StockManagement.Data.Models;

namespace StockManagement.Services.StockManagement
{
    public class Allocations
    {
        /// <summary>
        /// The stock keeping unit allocations.
        /// </summary>
        private readonly List<StockKeepingUnitAllocation> _allocations = new List<StockKeepingUnitAllocation>();

        /// <summary>
        /// The stock keeping unit allocations by order item Id.
        /// </summary>
        private Lazy<ILookup<OrderItemId, StockKeepingUnitAllocation>>? _allocationsByOrderItemId;

        /// <summary>
        /// The stock keeping unit allocations by stock keeping unit Id.
        /// </summary>
        private Lazy<ILookup<int, StockKeepingUnitAllocation>>? _allocationsByStockKeepingUnitId;

        /// <summary>
        /// Initializes a new instance of the <see cref="Allocations" /> class.
        /// </summary>
        public Allocations()
        {
            InitLookups();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Allocations" /> class.
        /// </summary>
        /// <param name="allocations">Allocations to add.</param>
        public Allocations(IEnumerable<StockKeepingUnitAllocation> allocations)
        {
            _allocations.AddRange(allocations);
            InitLookups();
        }

        /// <summary>
        /// Gets the stock keeping unit allocations.
        /// </summary>
        public IReadOnlyCollection<StockKeepingUnitAllocation> Values => _allocations;

        /// <summary>
        /// Adds the specified allocation.
        /// </summary>
        /// <param name="allocation">The allocation to add.</param>
        public void Add(StockKeepingUnitAllocation allocation)
        {
            AddRange(allocation);
        }

        /// <summary>
        /// Adds the specified allocations.
        /// </summary>
        /// <param name="allocations">The allocations to add.</param>
        public void AddRange(params StockKeepingUnitAllocation[] allocations)
        {
            AddRange((IEnumerable<StockKeepingUnitAllocation>)allocations);
        }

        /// <summary>
        /// Adds the specified allocations.
        /// </summary>
        /// <param name="allocations">The allocations to add.</param>
        public void AddRange(IEnumerable<StockKeepingUnitAllocation> allocations)
        {
            _allocations.AddRange(allocations);
            InitLookups();
        }

        /// <summary>
        /// Gets the stock keeping unit allocations by order item Id.
        /// </summary>
        /// <param name="id">The order item Id.</param>
        /// <returns>The stock keeping unit allocations.</returns>
        public IEnumerable<StockKeepingUnitAllocation> GetByOrderItemId(OrderItemId id)
        {
            if (_allocationsByOrderItemId == null)
            {
                return new List<StockKeepingUnitAllocation>();
            }

            return _allocationsByOrderItemId.Value[id];
        }

        /// <summary>
        /// Gets the stock keeping unit allocations by stock keeping unit Id.
        /// </summary>
        /// <param name="id">The stock keeping unit Id.</param>
        /// <returns>The stock keeping unit allocations.</returns>
        public IEnumerable<StockKeepingUnitAllocation> GetByStockKeepingUnitId(int id)
        {
            if (_allocationsByStockKeepingUnitId == null)
            {
                return new List<StockKeepingUnitAllocation>();
            }

            return _allocationsByStockKeepingUnitId.Value[id];
        }

        /// <summary>
        /// Initialize the lookups.
        /// </summary>
        private void InitLookups()
        {
            _allocationsByOrderItemId = new Lazy<ILookup<OrderItemId, StockKeepingUnitAllocation>>(() => Values.ToLookup(a => new OrderItemId(a.OrderId, a.OrderItemNumber)), true);
            _allocationsByStockKeepingUnitId = new Lazy<ILookup<int, StockKeepingUnitAllocation>>(() => Values.ToLookup(a => a.StockKeepingUnitId), true);
        }
    }
}
