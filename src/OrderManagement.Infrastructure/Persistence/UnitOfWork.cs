using OrderManagement.Application.Abstractions;
using OrderManagement.Infrastructure.Persistence.Repositories;

namespace OrderManagement.Infrastructure.Persistence;
public sealed class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;
    public UnitOfWork(AppDbContext context)
    {
        _context=context;
        Customers =new CustomerRepository(context);
        Orders = new OrderRepository(context);
    }

    public ICustomerRepository Customers {get;}
    public IOrderRepository Orders {get;}
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken)
    =>_context.SaveChangesAsync(cancellationToken);
}