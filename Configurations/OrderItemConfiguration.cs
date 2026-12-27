using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrderManagement.Api.Models;

namespace OrderManagement.Api.Configurations
{
    public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
    {
        public void Configure(EntityTypeBuilder<OrderItem> builder)
        {
            builder.HasKey(o => o.OrderItemId);

            builder.Property(o => o.Quantity).IsRequired();
            builder.ToTable(t =>
                t.HasCheckConstraint(
                    "CK_OrderItem_Quantity",
                    "[Quantity]>0"));

            builder.Property(o => o.UnitPrice)
                .IsRequired()
                .HasPrecision(18, 2);

            builder.HasOne(o => o.Order)
                .WithMany(o => o.OrderItems)
                .HasForeignKey(o => o.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(o => o.Product)
                .WithMany(o => o.OrderItems)
                .HasForeignKey(o => o.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
