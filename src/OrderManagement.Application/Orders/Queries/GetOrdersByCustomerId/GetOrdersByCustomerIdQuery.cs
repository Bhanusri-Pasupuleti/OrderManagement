using MediatR;
namespace OrderManagement.Application.Orders.Queries.GetOrdersByCustomerId;

public record GetOrdersByCustomerIdQuery(Guid CustomerId): IRequest<IReadOnlyList<OrderDto>?>;