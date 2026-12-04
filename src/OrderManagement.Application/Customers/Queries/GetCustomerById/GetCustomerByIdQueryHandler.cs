using MediatR;
using OrderManagement.Application.Abstractions;

namespace OrderManagement.Application.Customers.Queries.GetCustomerById;
public class GetCustomerByIdQueryHandler : IRequestHandler<GetCustomerByIdQuery, CustomerDto?>
{
    private readonly IUnitOfWork _unitOfWork;
    public GetCustomerByIdQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork=unitOfWork;
    }
    public async Task<CustomerDto?> Handle(GetCustomerByIdQuery request,CancellationToken cancellationToken)
    {
        var customer =await _unitOfWork.Customers.GetByIdAsync(request.CustomerId,cancellationToken);
        return customer is null? null:CustomerDto.From(customer);
    }
}