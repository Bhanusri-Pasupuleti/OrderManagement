
using OrderManagement.Domain.Customers;
using OrderManagement.Domain.Orders;
using OrderManagement.UnitTests.Common;
using OrderManagement.Application.Customers.Queries.GetCustomerById;
using OrderManagement.Infrastructure.Persistence;

namespace OrderManagement.UnitTests.Application;

public class GetCustomerByIdQueryHandlerTests: IDisposable
{
    private readonly SqliteTestDatabase _database = new();

    [Fact]
    public async Task Handle_WhenCustomerExists_ReturnsProfileAndOrdersNewestFirst()
    {
        var customer = Customer.Create("Ravi","Kumar","ravi@example.com","+919876543210","Hyderabad");
        var olderOrder = Order.Create(customer.CustomerId,new DateTime(2026,11,1,10,0,0,DateTimeKind.Utc),100m);
        var newerOrder = Order.Create(customer.CustomerId,new DateTime(2026,12,1,10,0,0,DateTimeKind.Utc),250.50m);

        await using (var seedContext = _database.CreateContext())
        {
            seedContext.Customers.Add(customer);
            seedContext.Orders.AddRange(olderOrder, newerOrder);
            await seedContext.SaveChangesAsync();
        }
        await using var queryContext = _database.CreateContext();
        var handler = new GetCustomerByIdQueryHandler(new UnitOfWork(queryContext));
        var result = await handler.Handle(new GetCustomerByIdQuery(customer.CustomerId), CancellationToken.None);
        Assert.NotNull(result);
        Assert.Equal("Ravi", result.FirstName);
        Assert.Equal("Kumar", result.LastName);
        Assert.Equal("ravi@example.com", result.Profile.Email);
        Assert.Equal("+919876543210", result.Profile.PhoneNumber);
        Assert.Equal("Hyderabad", result.Profile.Address);
        Assert.Equal(2, result.Orders.Count);
        Assert.Equal(newerOrder.OrderId, result.Orders[0].OrderId);
        Assert.Equal(250.50m, result.Orders[0].TotalAmount);
    }

    [Fact]
    public async Task Handle_WhenCustomerDoesNotExist_ReturnsNull()
    {
        await using var queryContext = _database.CreateContext();
        var handler = new GetCustomerByIdQueryHandler(new UnitOfWork(queryContext));
        var result = await handler.Handle(new GetCustomerByIdQuery(Guid.NewGuid()), CancellationToken.None);
        Assert.Null(result);
    }

    public void Dispose()
    {
        _database.Dispose();
    }
}