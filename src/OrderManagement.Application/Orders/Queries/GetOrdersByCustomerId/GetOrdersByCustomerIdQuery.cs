using MediatR;
namespace OrderManagement.Application.Orders.Queries.GetOrderByCustomerId;

public record GetOrdersByCustomerIdQuery(Guid CustomerId): IRequest<IReadOnlyList<OrderDto>?>;