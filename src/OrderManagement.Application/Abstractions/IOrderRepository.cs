using OrderManagement.Domain.Orders;
namespace OrderManagement.Application.Abstractions;

public interface IOrderRepository
{
    Task AddAsync(Order order, CancellationToken cancellationToken);
    Task<IReadOnlyList<Order>> GetOrderByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken);
}