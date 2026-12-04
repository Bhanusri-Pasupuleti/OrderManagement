using OrderManagement.Domain.Customers;

namespace OrderManagement.Application.Customers.Queries.GetCustomerById;

public record CustomerProfileDto(string Email,string PhoneNumber,string Address)
{
    public static CustomerProfileDto From(CustomerProfile profile)=>
    new CustomerProfileDto(profile.Email,profile.PhoneNumber,profile.Address);
}