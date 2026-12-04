using MediatR;
using OrderManagement.Application.Abstractions;

namespace OrderManagement.Application.Orders.Queries.GetOrderByCustomerId;
public class GetOrderByCustomerIdQueryHandler : IRequestHandler<GetOrderByCustomerIdQuery, IReadOnlyList<OrderDto>?>
{
    private readonly IUnitOfWork _unitOfWork;
    public GetOrderByCustomerIdQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork=unitOfWork;
    }
    public async Task<IReadOnlyList<OrderDto>?> Handle(GetOrderByCustomerIdQuery request, CancellationToken cancellationToken)
    {
        if(!await _unitOfWork.Customers.ExistsAsync(request.CustomerId, cancellationToken))
            return null;

        var orders = await _unitOfWork.Orders.GetOrderByCustomerIdAsync(request.CustomerId,cancellationToken);
        return orders.Select(OrderDto.From).ToList();
    }
}