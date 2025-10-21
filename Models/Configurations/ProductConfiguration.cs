using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Models.Configurations
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.HasKey(P => P.Id);

            // Index
            builder.Property(P => P.Name).IsRequired().HasMaxLength(200);
            builder.HasIndex(P => P.Name);

            builder.Property(P => P.Description).IsRequired().HasColumnType("nvarchar(max)");

            builder.Property(P => P.Price).IsRequired().HasColumnType("decimal(18,2)");

            builder.Property(P => P.Stock).IsRequired().HasColumnType("int");

            // Relationship with OrderProduct
            builder.HasMany(p => p.OrderProducts)
                   .WithOne(op => op.Product)
                   .HasForeignKey(op => op.ProductId)
                   .OnDelete(DeleteBehavior.Restrict);


        }
    }
}
