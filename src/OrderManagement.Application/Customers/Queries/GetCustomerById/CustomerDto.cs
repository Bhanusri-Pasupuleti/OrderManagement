using OrderManagement.Application.Orders;
using OrderManagement.Domain.Customers;
using OrderManagement.Domain.Orders;
namespace OrderManagement.Application.Customers.Queries.GetCustomerById;

public record CustomerDto(Guid CustomerId,string FirstName,string LastName,
CustomerProfileDto profile,IReadOnlyList<OrderDto> Orders)
{
    public static CustomerDto From(Customer customer)=> new(customer.CustomerId,
    customer.FirstName,customer.LastName,CustomerProfileDto.From(customer.Profile),
    customer.Orders.OrderByDescending(o=>o.OrderDate).Select(OrderDto.From).ToList());
}