using OrderManagement.Domain.Common;
using OrderManagement.Domain.Customers;

namespace OrderManagement.UnitTests.Domain;

public class CustomerTests
{
    [Fact]
    public void Create_WithValidData_CreatesProfileLinkedToCustomer()
    {
        var customer = Customer.Create("Ravi","Kumar","ravi@example.com","+919876543210","Hyderabad");

        Assert.NotEqual(Guid.Empty, customer.CustomerId);
        Assert.NotNull(customer.Profile);
        Assert.Equal(customer.CustomerId, customer.Profile.CustomerId);
        Assert.Equal("ravi@example.com", customer.Profile.Email);
        Assert.Empty(customer.Orders);
    }

    [Fact]
    public void Create_TrimsWhitespaceFromNames()
    {
        var customer = Customer.Create("   Ravi"," Kumar ","ravi@example.com","+919876543210","Hyderabad");
        Assert.Equal("Ravi", customer.FirstName);
        Assert.Equal("Kumar", customer.LastName);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WhenFirstNameIsBlank_ThrowsDomainException(string firstName)
    {
        Assert.Throws<DomainException>(()=>
        Customer.Create(firstName,"Kumar","ravi@example.com","+919876543210","Hyderabad"));
        
    }
}