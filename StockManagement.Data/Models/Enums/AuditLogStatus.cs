namespace StockManagement.Data.Models.Enums
{
    public enum AuditLogStatus
    {
        /// <summary>
        /// Audit log has not been processed yet.
        /// </summary>
        Created = 0,

        /// <summary>
        /// Audit log has been processed.
        /// </summary>
        Processed = 1,

        /// <summary>
        /// Audit log has been processed with error.
        /// </summary>
        Error = 2
    }
}
