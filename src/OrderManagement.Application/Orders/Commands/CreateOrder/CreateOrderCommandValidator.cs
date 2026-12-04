using FluentValidation;
using OrderManagement.Application.Abstractions;

namespace OrderManagement.Application.Orders.Commands.CreateOrder;

public class CreateOrderCommandValidator : AbstractValidator<CreateOrderCommand>
{
    private readonly IUnitOfWork _unitOfWork;
    public CreateOrderCommandValidator(IUnitOfWork unitOfWork)
    {
        _unitOfWork =unitOfWork;

        RuleFor (x=>x.CustomerId).Cascade(CascadeMode.Stop).
        NotEmpty().WithMessage("CustomerId is required.").
        MustAsync(CustomerExists).WithMessage("Customer does not exist.");
        
        RuleFor(x=>x.OrderDate).NotEmpty().WithMessage("Order date is required.");
        RuleFor(x=>x.TotalAmount).GreaterThan(0).WithMessage("Total amount must be greater than zero.");
    }

    private Task<bool> CustomerExists(Guid customerId, CancellationToken cancellationToken)
     => _unitOfWork.Customers.ExistsAsync(customerId, cancellationToken);
    
}