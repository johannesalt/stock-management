using StockManagement.Data.Models;
using StockManagement.Repositories.AuditLogs;

namespace StockManagement.Services.AuditLogs
{
    public class AuditLogService : IAuditLogService
    {
        /// <summary>
        /// Used to add and retrieve the audit logs.
        /// </summary>
        private readonly IAuditLogRepository _repository;

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditLogService"/> class.
        /// </summary>
        /// <param name="repository">Used to add and retrieve the audit logs.</param>
        public AuditLogService(IAuditLogRepository repository)
        {
            _repository = repository;
        }

        /// <inheritdoc />
        public async Task<int> CountAsync(CancellationToken cancellationToken = default)
        {
            return await _repository.CountAsync(cancellationToken);
        }

        /// <inheritdoc />
        public async Task<List<AuditLog>> GetAllAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
        {
            List<AuditLog> auditLogs = await _repository.GetAllAsync(pageNumber, pageSize, cancellationToken);
            return auditLogs;
        }
    }
}
