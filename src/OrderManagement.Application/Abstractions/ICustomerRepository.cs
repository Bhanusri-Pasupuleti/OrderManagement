using OrderManagement.Domain.Customers;
namespace OrderManagement.Application.Abstractions;
public interface ICustomerRepository
{
    Task AddAsync(Customer customer,CancellationToken cancellationToken);
    Task<bool> ExistsAsync(Guid customerId, CancellationToken cancellationToken);
    Task<Customer?> GetByIdAsync(Guid customerId, CancellationToken cancellationToken);

}