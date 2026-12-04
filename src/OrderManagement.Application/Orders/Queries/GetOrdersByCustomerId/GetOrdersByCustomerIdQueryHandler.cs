using MediatR;
using OrderManagement.Application.Abstractions;

namespace OrderManagement.Application.Orders.Queries.GetOrdersByCustomerId;
public class GetOrdersByCustomerIdQueryHandler : IRequestHandler<GetOrdersByCustomerIdQuery, IReadOnlyList<OrderDto>?>
{
    private readonly IUnitOfWork _unitOfWork;
    public GetOrdersByCustomerIdQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork=unitOfWork;
    }
    public async Task<IReadOnlyList<OrderDto>?> Handle(GetOrdersByCustomerIdQuery request, CancellationToken cancellationToken)
    {
        if(!await _unitOfWork.Customers.ExistsAsync(request.CustomerId, cancellationToken))
            return null;

        var orders = await _unitOfWork.Orders.GetOrdersByCustomerIdAsync(request.CustomerId,cancellationToken);
        return orders.Select(OrderDto.From).ToList();
    }
}