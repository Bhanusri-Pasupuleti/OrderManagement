using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrderManagement.Domain.Customers;
namespace OrderManagement.Infrastructure.Persistence.Configurations;
internal class CustomerProfileConfiguration : IEntityTypeConfiguration<CustomerProfile>
{
    public void Configure(EntityTypeBuilder<CustomerProfile> builder)
    {
        builder.ToTable("CustomerProfiles");
        builder.HasKey(p=>p.CustomerId);
        builder.Property(p=>p.Email).IsRequired().HasMaxLength(256);
        builder.Property(p=>p.PhoneNumber).IsRequired().HasMaxLength(20);
        builder.Property(p=>p.Address).IsRequired().HasMaxLength(500);
    }
}