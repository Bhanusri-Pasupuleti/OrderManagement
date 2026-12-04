using Microsoft.EntityFrameworkCore;
using OrderManagement.Domain.Customers;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace OrderManagement.Infrastructure.Persistence.Configurations;

internal class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("Customers");
        builder.HasKey(c=>c.CustomerId);
        builder.Property(c=>c.CustomerId).ValueGeneratedNever();
        builder.Property(c=>c.FirstName).IsRequired().HasMaxLength(50);
        builder.Property(c=>c.LastName).IsRequired().HasMaxLength(50);

        builder.HasOne(c=>c.Profile).WithOne().HasForeignKey<CustomerProfile>(p=>p.CustomerId).
        OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(c=>c.Profile).IsRequired();

        builder.HasMany(c=>c.Orders).WithOne().HasForeignKey(o=>o.CustomerId).
        OnDelete(DeleteBehavior.Restrict);
        builder.Navigation(c=>c.Orders).HasField("_orders").UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}