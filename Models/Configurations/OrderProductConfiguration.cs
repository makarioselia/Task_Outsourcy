using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Models.Configurations
{
    public class OrderProductConfiguration : IEntityTypeConfiguration<OrderProduct>
    {
        public void Configure(EntityTypeBuilder<OrderProduct> builder)
        {
            // 🔑 Composite Primary Key
            builder.HasKey(op => new { op.OrderId, op.ProductId });

            // Relationships
            builder.HasOne(op => op.Order)
                   .WithMany(o => o.OrderProducts)
                   .HasForeignKey(op => op.OrderId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(op => op.Product)
                   .WithMany(p => p.OrderProducts)
                   .HasForeignKey(op => op.ProductId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Extra columns
            builder.Property(op => op.Quantity)
                   .IsRequired()
                   .HasDefaultValue(1);

            builder.Property(op => op.PriceAtOrder)
                   .IsRequired()
                   .HasColumnType("decimal(18,2)");
        }
    }
}
