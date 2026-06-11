using StockManagement.Data.Models;

namespace StockManagement.Services.AuditLogs
{
    public interface IAuditLogProcessingService
    {
        /// <summary>
        /// Processes the audit log entries.
        /// </summary>
        /// <param name="auditLogEntries">Audit log entries to process.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns>A task object represent the operation.</returns>
        Task ProcessAsync(IEnumerable<AuditLog> auditLogEntries, CancellationToken cancellationToken = default);

        /// <summary>
        /// Processes the audit log entry.
        /// </summary>
        /// <param name="auditEntry">The audit log entry to process.</param>
        /// <param name="cancellationToken">Used to receive notice of cancellation.</param>
        /// <returns>A task object represent the operation.</returns>
        Task ProcessAsync(AuditLog auditEntry, CancellationToken cancellationToken = default);
    }
}
