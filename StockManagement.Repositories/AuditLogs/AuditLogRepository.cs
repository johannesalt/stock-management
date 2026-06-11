using Microsoft.EntityFrameworkCore;
using StockManagement.Data;
using StockManagement.Data.Models;
using StockManagement.Data.Models.Enums;

namespace StockManagement.Repositories.AuditLogs
{
    public class AuditLogRepository : Repository<AuditLog>, IAuditLogRepository
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AuditLogRepository" /> class.
        /// </summary>
        /// <param name="context">Used to access the underlying storage.</param>
        public AuditLogRepository(StockManagementContext context) : base(context)
        {
        }

        /// <inheritdoc />
        public async Task<int> CountAsync(CancellationToken cancellationToken = default)
        {
            int count = await _context.AuditLogs.CountAsync(cancellationToken);
            return count;
        }

        /// <inheritdoc />
        public async Task<List<AuditLog>> GetAllAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
        {
            List<AuditLog> auditEntries = await _context.AuditLogs
                .OrderByDescending(auditEntry => auditEntry.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);
            return auditEntries;
        }

        /// <inheritdoc />
        public override async Task<AuditLog?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            AuditLog? auditLog = await FindAsync(g => g.Id == id, cancellationToken);
            return auditLog;
        }

        /// <inheritdoc />
        public async Task<List<AuditLog>> GetNotProcessedAsync(int? numberOfRecords = null, CancellationToken cancellationToken = default)
        {
            IQueryable<AuditLog> query = _context.AuditLogs
                .Where(auditEntry => auditEntry.Status == AuditLogStatus.Created)
                .OrderBy(auditEntry => auditEntry.Timestamp);

            if (numberOfRecords != null)
            {
                query = query.Take((int)numberOfRecords);
            }

            return await query.ToListAsync(cancellationToken);
        }
    }
}
