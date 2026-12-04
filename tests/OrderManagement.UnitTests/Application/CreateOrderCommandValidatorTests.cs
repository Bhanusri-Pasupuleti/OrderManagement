using NSubstitute;
using OrderManagement.Application.Abstractions;
using OrderManagement.Application.Orders.Commands.CreateOrder;

namespace OrderManagement.UnitTests.Application;

public class CreateOrderCommandValidatorTests
{
    private readonly IUnitOfWork _unitOfWork =Substitute.For<IUnitOfWork>();
    private readonly ICustomerRepository _customers = Substitute.For<ICustomerRepository>();
    private readonly CreateOrderCommandValidator _validator;
    public CreateOrderCommandValidatorTests()
    {
        _unitOfWork.Customers.Returns(_customers);
        _validator = new CreateOrderCommandValidator(_unitOfWork);
    }

    private static CreateOrderCommand ValidCommand(Guid customerId)
    {
        return new(customerId, new DateTime(2026,12,1,10,0,0,DateTimeKind.Utc),150m);
    }

    [Fact]
    public async Task Validate_WhenCustomerExists_Passes()
    {
        var command = ValidCommand(Guid.NewGuid());
        _customers.ExistsAsync(command.CustomerId,Arg.Any<CancellationToken>()).Returns(true);

        var result = await _validator.ValidateAsync(command);
        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Validate_WhenCustomerDoesNotExist_FailsOnCustomerId()
    {
        var command = ValidCommand(Guid.NewGuid());
        _customers.ExistsAsync(command.CustomerId,Arg.Any<CancellationToken>()).Returns(false);
        var result = await _validator.ValidateAsync(command);
        var error = Assert.Single(result.Errors);
        Assert.Equal(nameof(CreateOrderCommand.CustomerId),error.PropertyName);
        Assert.Equal("Customer does not exist.",error.ErrorMessage);
    }

    [Fact]
    public async Task Validate_WhenTotalisZero_FailsOnTotalAmount()
    {
        var command = ValidCommand(Guid.NewGuid()) with {TotalAmount =0m};
        _customers.ExistsAsync(command.CustomerId,Arg.Any<CancellationToken>()).Returns(true);
        var result = await _validator.ValidateAsync(command);
        var error = Assert.Single(result.Errors);
        Assert.Equal(nameof(CreateOrderCommand.TotalAmount),error.PropertyName);
    }

    [Fact]
    public async Task Validate_WhenCUstomeIdIsEmpty_DoesNotQueryDatabase()
    {
        var command = ValidCommand(Guid.Empty);
        var result = await _validator.ValidateAsync(command);

        Assert.False(result.IsValid);
        await _customers.DidNotReceive().ExistsAsync(Arg.Any<Guid>(),Arg.Any<CancellationToken>());
    }
}