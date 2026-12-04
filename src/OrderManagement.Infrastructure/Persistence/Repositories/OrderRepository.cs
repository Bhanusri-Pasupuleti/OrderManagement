using Microsoft.EntityFrameworkCore;
using OrderManagement.Application.Abstractions;
using OrderManagement.Domain.Orders;

namespace OrderManagement.Infrastructure.Persistence.Repositories;

internal sealed class OrderRepository : IOrderRepository
{
    private readonly AppDbContext _context;
    public OrderRepository(AppDbContext context)
    {
        _context=context;
    }
    public Task AddAsync(Order order, CancellationToken cancellationToken)
    {
        _context.Orders.Add(order);
        return Task.CompletedTask;
    }
    public async Task<IReadOnlyList<Order>> GetOrdersByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken)
    {
        return await _context.Orders.AsNoTracking()
        .Where(o=>o.CustomerId==customerId).OrderByDescending(o=>o.OrderDate).ToListAsync(cancellationToken);
    }
}