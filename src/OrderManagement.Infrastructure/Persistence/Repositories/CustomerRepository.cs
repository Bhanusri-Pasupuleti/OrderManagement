using Microsoft.EntityFrameworkCore;
using OrderManagement.Domain.Customers;
using OrderManagement.Application.Abstractions;
namespace OrderManagement.Infrastructure.Persistence.Repositories;
internal sealed class CustomerRepository:ICustomerRepository
{
    private readonly AppDbContext _context;
    public CustomerRepository(AppDbContext context)
    {
        _context = context;
    }
    public Task AddAsync(Customer customer, CancellationToken cancellationToken)
    {
        _context.Customers.Add(customer);
        return Task.CompletedTask;
    }
    public Task<bool> ExistsAsync(Guid customerId, CancellationToken cancellationToken)
    {
        return _context.Customers.AnyAsync(c => c.CustomerId == customerId, cancellationToken);
    }
    public Task<Customer?> GetByIdAsync(Guid customerId,CancellationToken cancellationToken)
    {
        return _context.Customers.AsNoTracking().Include(c=>c.Profile)
        .Include(c=>c.Orders).FirstOrDefaultAsync(c=>c.CustomerId==customerId,cancellationToken);
    }
}