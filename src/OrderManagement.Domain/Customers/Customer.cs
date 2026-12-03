using OrderManagement.Domain.Common;
using OrderManagement.Domain.Orders;

namespace OrderManagement.Domain.Customers;
public class Customer
{
    private readonly List<Order> _orders = new List<Order>();

    public Guid CustomerId { get; private set; }
    public string FirstName { get; private set; } =null!;
    public string LastName { get; private set; } =null!;
    public CustomerProfile Profile { get; private set; }=null!;
    public IReadOnlyCollection<Order> Orders => _orders.AsReadOnly();

    private Customer() { } // For EF Core

    public static Customer Create(string firstName, string lastName,string email, string phoneNumber, string address)
    {
        if (string.IsNullOrWhiteSpace(firstName))
            throw new DomainException("First name cannot be empty.");
        if (string.IsNullOrWhiteSpace(lastName))
            throw new DomainException("Last name cannot be empty.");
        
        var customer = new Customer
        {
            CustomerId = Guid.CreateVersion7(),
            FirstName = firstName.Trim(),
            LastName = lastName.Trim()
        };

        customer.Profile = new CustomerProfile(customer.CustomerId, email, phoneNumber, address);

        return customer;
    }
   
}