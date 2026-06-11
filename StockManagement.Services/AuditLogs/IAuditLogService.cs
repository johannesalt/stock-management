using StockManagement.Data.Models;

namespace StockManagement.Services.AuditLogs
{
    public interface IAuditLogService
    {
        /// <summary>
        /// Gets the total number of audit logs.
        /// </summary>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns>Total number of audit logs.</returns>
        Task<int> CountAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets all audit logs.
        /// </summary>
        /// <param name="pageNumber">Current page number.</param>
        /// <param name="pageSize">Number of items to display per page.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns>The audit logs.</returns>
        Task<List<AuditLog>> GetAllAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    }
}
