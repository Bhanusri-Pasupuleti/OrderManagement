using OrderManagement.Domain.Common;
namespace OrderManagement.Domain.Customers;
public class CustomerProfile
{
    public Guid CustomerId { get; private set; }
    public string Email { get; private set; }=null!;
    public string PhoneNumber { get; private set; } =null!;
    public string Address { get; private set; } = null!;
    private CustomerProfile() { } // For EF Core

    internal CustomerProfile(Guid customerId, string email,
        string phoneNumber, string address)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new DomainException("Email cannot be empty.");
        if (string.IsNullOrWhiteSpace(phoneNumber))
            throw new DomainException("Phone number cannot be empty.");
        if (string.IsNullOrWhiteSpace(address))
            throw new DomainException("Address cannot be empty.");
        CustomerId = customerId;
        
        Email = email.Trim();
        PhoneNumber = phoneNumber.Trim();
        Address = address.Trim();
    }
}