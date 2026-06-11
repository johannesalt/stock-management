using StockManagement.Data.Models;

namespace StockManagement.Repositories.AuditLogs
{
    public interface IAuditLogRepository : IRepository<AuditLog>
    {
        /// <summary>
        /// Gets the total number of audit entries.
        /// </summary>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns>Total number of audit entries.</returns>
        Task<int> CountAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets all audit entries.
        /// </summary>
        /// <param name="pageNumber">Current page number.</param>
        /// <param name="pageSize">Number of items to display per page.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns>The audit entries.</returns>
        Task<List<AuditLog>> GetAllAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets all not processed audit logs.
        /// </summary>
        /// <param name="numberOfRecords">Number of records to receive.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns>All not processed audit logs.</returns>
        Task<List<AuditLog>> GetNotProcessedAsync(int? numberOfRecords = null, CancellationToken cancellationToken = default);
    }
}
