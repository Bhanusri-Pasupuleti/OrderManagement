using MediatR;
namespace OrderManagement.Application.Orders.Queries.GetOrderByCustomerId;

public record GetOrderByCustomerIdQuery(Guid CustomerId): IRequest<IReadOnlyList<OrderDto>?>;