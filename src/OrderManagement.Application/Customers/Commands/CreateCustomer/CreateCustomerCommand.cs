  using MediatR;
  namespace OrderManagement.Application.Customers.Commands.CreateCustomer;

  public record CreateCustomerCommand(string FirstName, string LastName, string Email, string PhoneNumber, string Address) : IRequest<Guid>;
  