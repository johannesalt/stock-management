using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using StockManagement.Data.Models;
using StockManagement.Data.Models.Enums;
using System.Linq.Expressions;

namespace StockManagement.Data.Configurations
{
    public class Test : ValueConverter<OrderStatus, int>
    {
        public Test(ConverterMappingHints? mappingHints = null) : base(ToProvider(), ToModel(), mappingHints)
        {
        }

        private static Expression<Func<int, OrderStatus>> ToModel()
        {
            return x => (OrderStatus)x;
        }

        private static Expression<Func<OrderStatus, int>> ToProvider()
        {
            return x => (int)x;
        }
    }

    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        /// <inheritdoc />
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.ToTable("Order");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.CreatedOn).HasConversion(new DateTimeOffsetToBinaryConverter());

            builder.Property(e => e.Id).UseAutoincrement();

            builder.Property(e => e.ModifiedOn).HasConversion(new DateTimeOffsetToBinaryConverter());

            builder.Property(e => e.Priority).HasConversion<EnumToNumberConverter<Priority, int>>();

            builder.Property(e => e.Status).HasConversion(new Test());

            builder.HasOne(e => e.Customer)
                .WithMany()
                .HasForeignKey(e => e.CustomerId)
                .IsRequired();
        }
    }
}