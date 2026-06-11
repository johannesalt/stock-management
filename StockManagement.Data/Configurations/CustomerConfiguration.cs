using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StockManagement.Data.Models;

namespace StockManagement.Data.Configurations
{
    public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
    {
        /// <inheritdoc />
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            builder.ToTable("Customer");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id).UseAutoincrement();

            builder.Property(e => e.Name)
                .HasMaxLength(256)
                .IsRequired();
        }
    }
}