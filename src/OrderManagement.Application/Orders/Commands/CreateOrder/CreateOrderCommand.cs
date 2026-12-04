using MediatR;

namespace OrderManagement.Application.Orders.Commands.CreateOrder;

public record CreateOrderCommand(Guid CustomerId,DateTime OrderDate,decimal TotalAmount) : IRequest<Guid>;