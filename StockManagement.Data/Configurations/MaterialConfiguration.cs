using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StockManagement.Data.Models;

namespace StockManagement.Data.Configurations
{
    public class MaterialConfiguration : IEntityTypeConfiguration<Material>
    {
        /// <inheritdoc />
        public void Configure(EntityTypeBuilder<Material> builder)
        {
            builder.ToTable("Material");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id).UseAutoincrement();

            builder.Property(e => e.Name)
                .HasMaxLength(256)
                .IsRequired();
        }
    }
}