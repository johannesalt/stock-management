using Microsoft.EntityFrameworkCore;
using StockManagement.Data.Models.Enums;

namespace StockManagement.Data.Models
{
    public class AuditLog
    {
        /// <summary>
        /// Gets or sets the Id.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the name of the entity.
        /// </summary>
        public string? EntityName { get; set; }

        /// <summary>
        /// Gets or sets the key values.
        /// </summary>
        public string? EntityId { get; set; }

        /// <summary>
        /// Gets or sets the change type.
        /// </summary>
        public EntityState? ChangeType { get; set; }

        /// <summary>
        /// Gets or sets the old value.
        /// </summary>
        public string? OldValues { get; set; }

        /// <summary>
        /// Gets or sets the new value.
        /// </summary>
        public string? NewValues { get; set; }

        /// <summary>
        /// Gets or sets the status of the audit log entry.
        /// </summary>
        public AuditLogStatus Status { get; set; }

        /// <summary>
        /// Gets or sets the timestamp.
        /// </summary>
        public DateTimeOffset Timestamp { get; set; }
    }
}
