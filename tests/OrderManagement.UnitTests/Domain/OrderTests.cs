using OrderManagement.Domain.Common;
using OrderManagement.Domain.Orders;

namespace OrderManagement.UnitTests.Domain;

public class OrderTests
{
    private static readonly DateTime SampleDate = new(2026,12,1,20,0,0,DateTimeKind.Utc);

    [Fact]
    public void Create_WithValidData_SetsAllProperties()
    {
        var customerId = Guid.NewGuid();
        var order = Order.Create(customerId,SampleDate,250.75m);
        Assert.NotEqual(Guid.Empty,order.OrderId);
        Assert.Equal(customerId, order.CustomerId);
        Assert.Equal(SampleDate, order.OrderDate);
        Assert.Equal(250.75m,order.TotalAmount);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-50)]
    public void Create_WhenTotalIsNotPositive_ThrowsDomainException(int totalAmount)
    {
        var exception = Assert.Throws<DomainException>(
           () => Order.Create(Guid.NewGuid(),SampleDate,totalAmount));

        Assert.Equal("Total amount must be greater than zero.",exception.Message);
    }
    [Fact]
    public void Create_WhenOrderDateIsMissing_ThrowsDomainException()
    {
        Assert.Throws<DomainException>(()=>Order.Create(Guid.NewGuid(),default,100m));
    }
}