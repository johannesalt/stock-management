using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StockManagement.Data.Models;

namespace StockManagement.Data.Configurations
{
    public class StockKeepingUnitConfiguration : IEntityTypeConfiguration<StockKeepingUnit>
    {
        /// <inheritdoc />
        public void Configure(EntityTypeBuilder<StockKeepingUnit> builder)
        {
            builder.ToTable("StockKeepingUnit");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.AvailableQuantity).HasPrecision(15, 3);

            builder.Property(e => e.Id).UseAutoincrement();

            builder.Property(e => e.Quantity).HasPrecision(15, 3);

            builder.HasMany(e => e.Allocations)
                .WithOne(e => e.StockKeepingUnit)
                .HasForeignKey(e => e.StockKeepingUnitId);

            builder.HasOne(e => e.Material)
                .WithMany()
                .HasForeignKey(e => e.MaterialId);
        }
    }
}