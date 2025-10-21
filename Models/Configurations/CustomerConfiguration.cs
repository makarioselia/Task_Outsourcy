using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Models.Configurations
{
    public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            // Primary Key
            builder.HasKey(c => c.Id);

            // Properties
            builder.Property(c => c.FullName)
                   .IsRequired()
                   .HasMaxLength(200)
                   .HasColumnType("nvarchar(200)");

            builder.Property(c => c.EmailAddress)
                   .IsRequired()
                   .HasMaxLength(150)
                   .HasColumnType("nvarchar(150)");

            builder.Property(c => c.PhoneNumber)
                   .IsRequired()
                   .HasMaxLength(14)
                   .HasColumnType("nvarchar(14)");

            // Unique Index on Email
            builder.HasIndex(c => c.EmailAddress).IsUnique();

            // Relationship: Customer (1) -> Orders (Many)
            builder.HasMany(c => c.Orders)
                   .WithOne(o => o.Customer)
                   .HasForeignKey(o => o.CustomerId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
