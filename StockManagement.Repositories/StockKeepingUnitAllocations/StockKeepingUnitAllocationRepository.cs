using Microsoft.EntityFrameworkCore;
using StockManagement.Data;
using StockManagement.Data.Models;

namespace StockManagement.Repositories.StockKeepingUnitAllocations
{
    public class StockKeepingUnitAllocationRepository : Repository<StockKeepingUnitAllocation>, IStockKeepingUnitAllocationRepository
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="StockKeepingUnitAllocationRepository" /> class.
        /// </summary>
        /// <param name="context">Used to access the underlying storage.</param>
        public StockKeepingUnitAllocationRepository(StockManagementContext context) : base(context)
        {
        }

        /// <inheritdoc />
        public override async Task<StockKeepingUnitAllocation?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            StockKeepingUnitAllocation? allocation = await FindAsync(a => a.Id == id, cancellationToken);
            return allocation;
        }

        /// <inheritdoc />
        public async Task<List<StockKeepingUnitAllocation>> GetByOrderIdAsync(int orderId, CancellationToken cancellationToken = default)
        {
            List<StockKeepingUnitAllocation> allocations = await _context.StockKeepingUnitAllocations
                .Where(allocation => allocation.OrderId == orderId)
                .ToListAsync(cancellationToken);
            return allocations;
        }

        /// <inheritdoc />
        public async Task<List<StockKeepingUnitAllocation>> GetByOrderItemIdAsync(OrderItemId orderItemId, CancellationToken cancellationToken = default)
        {
            List<StockKeepingUnitAllocation> allocations = await _context.StockKeepingUnitAllocations
                .Where(allocation => allocation.OrderId == orderItemId.OrderId)
                .Where(allocation => allocation.OrderItemNumber == orderItemId.ItemNumber)
                .ToListAsync(cancellationToken);
            return allocations;
        }
    }
}
