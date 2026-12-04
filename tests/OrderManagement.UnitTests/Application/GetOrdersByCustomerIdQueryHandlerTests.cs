
using OrderManagement.Application.Orders.Queries.GetOrdersByCustomerId;
using OrderManagement.Domain.Customers;
using OrderManagement.Infrastructure.Persistence;
using OrderManagement.UnitTests.Common;

namespace OrderManagement.UnitTests.Application;

public class GetOrdersByCustomerIdQueryHandlerTests: IDisposable
{
    private readonly SqliteTestDatabase _database = new();

    [Fact]
    public async Task Handle_WhenCustomerHasNoOrders_ReturnsEmptyList()
    {
        var customer = Customer.Create("Ravi","Kumar","ravi@example.com","+919876543210","Hyderabad");
        await using (var seedContext = _database.CreateContext())
        {
            seedContext.Customers.Add(customer);
            await seedContext.SaveChangesAsync();
        }
        await using var queryContext = _database.CreateContext();
        var handler = new GetOrdersByCustomerIdQueryHandler(new UnitOfWork(queryContext));
        var result = await handler.Handle(new GetOrdersByCustomerIdQuery(customer.CustomerId), CancellationToken.None);
        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public async Task Handle_WhenCustomerDoesNotExist_ReturnsNull()
    {
        await using var queryContext = _database.CreateContext();
        var handler = new GetOrdersByCustomerIdQueryHandler(new UnitOfWork(queryContext));
        var result = await handler.Handle(new GetOrdersByCustomerIdQuery(Guid.NewGuid()), CancellationToken.None);
        Assert.Null(result);
    }
    public void Dispose()
    {
        _database.Dispose();
    }
}