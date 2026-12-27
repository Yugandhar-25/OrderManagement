using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrderManagement.Api.Models;

namespace OrderManagement.Api.Configurations
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.ToTable(t =>
            t.HasCheckConstraint(
                "CK_Products_AvailableStock",
                "[AvailableStock] >= 0"));

            builder.HasKey(p => p.ProductId);

            builder.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(p=>p.Price)
                .IsRequired()
                .HasPrecision(18, 2);

            builder.Property(p => p.AvailableStock)
                .IsRequired()
                .HasDefaultValue(0);

            builder.HasMany(p => p.OrderItems)
                .WithOne(o => o.Product)
                .HasForeignKey(o => o.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
