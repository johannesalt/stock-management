using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using StockManagement.Data.Models;
using StockManagement.Data.Models.Enums;

namespace StockManagement.Data.Configurations
{
    internal class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
    {
        /// <inheritdoc />
        public void Configure(EntityTypeBuilder<AuditLog> builder)
        {
            builder.ToTable("AuditLog");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id).UseAutoincrement();

            builder.Property(e => e.ChangeType).HasConversion(new EnumToNumberConverter<EntityState, int>());

            builder.Property(e => e.EntityName).HasMaxLength(256);

            builder.Property(e => e.EntityId).HasMaxLength(256);

            builder.Property(e => e.Status).HasConversion(new EnumToNumberConverter<AuditLogStatus, int>());

            builder.Property(e => e.Timestamp).HasConversion(new DateTimeOffsetToBinaryConverter());
        }
    }
}
