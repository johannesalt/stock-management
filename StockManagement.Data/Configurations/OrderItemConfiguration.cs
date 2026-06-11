using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using StockManagement.Data.Models;

namespace StockManagement.Data.Configurations
{
    public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
    {
        /// <inheritdoc />
        public void Configure(EntityTypeBuilder<OrderItem> builder)
        {
            builder.ToTable("OrderItem");

            builder.HasKey(e => new { e.OrderId, e.ItemNumber });

            builder.Property(e => e.CreatedOn).HasConversion(new DateTimeOffsetToBinaryConverter());

            builder.Property(e => e.ItemNumber).ValueGeneratedNever();

            builder.Property(e => e.ModifiedOn).HasConversion(new DateTimeOffsetToBinaryConverter());

            builder.Property(e => e.Quantity).HasPrecision(15, 3);

            builder.Property(e => e.Status).HasConversion<int>();

            builder.HasOne(e => e.Order)
                .WithMany(e => e.Items)
                .HasForeignKey(e => e.OrderId)
                .IsRequired();

            builder.HasOne(e => e.Material)
                .WithMany()
                .HasForeignKey(e => e.MaterialId)
                .IsRequired();
        }
    }
}