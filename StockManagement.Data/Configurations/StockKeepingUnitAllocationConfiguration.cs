using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using StockManagement.Data.Models;

namespace StockManagement.Data.Configurations
{
    public class StockKeepingUnitAllocationConfiguration : IEntityTypeConfiguration<StockKeepingUnitAllocation>
    {
        /// <inheritdoc />
        public void Configure(EntityTypeBuilder<StockKeepingUnitAllocation> builder)
        {
            builder.ToTable("StockKeepingUnitAllocation");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.CreatedOn).HasConversion(new DateTimeOffsetToBinaryConverter());

            builder.Property(e => e.Id).UseAutoincrement();

            builder.Property(e => e.Quantity).HasPrecision(15, 3);

            builder.HasOne(e => e.OrderItem)
                .WithMany()
                .HasPrincipalKey(e => new { e.OrderId, e.ItemNumber })
                .HasForeignKey(e => new { e.OrderId, e.OrderItemNumber });
        }
    }
}