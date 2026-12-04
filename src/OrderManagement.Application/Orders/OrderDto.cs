using OrderManagement.Domain.Orders;

namespace OrderManagement.Application.Orders;

public record OrderDto(Guid OrderId,DateTime Orderdate,decimal TotalAmount)
{
    public static OrderDto From(Order order)=>new OrderDto(order.OrderId,order.OrderDate,order.TotalAmount);
}