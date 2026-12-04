using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using OrderManagement.Application.Abstractions;
using OrderManagement.Application.Orders.Commands.CreateOrder;
using OrderManagement.Domain.Orders;
using OrderManagement.Domain.Common;

namespace OrderManagement.UnitTests.Application;

public class CreateOrderCommandHandlerTests
{
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly IOrderRepository _orders = Substitute.For<IOrderRepository>();
    private readonly CreateOrderCommandHandler _handler;
    public CreateOrderCommandHandlerTests()
    {
        _unitOfWork.Orders.Returns(_orders);
        _handler = new CreateOrderCommandHandler(_unitOfWork, NullLogger<CreateOrderCommandHandler>.Instance);
    }

    [Fact]
    public async Task Handle_WithValidCommand_AddsOrderAndSavesOnce()
    {
        var command = new CreateOrderCommand(Guid.NewGuid(),
        new DateTime(2026,12,1,10,0,0, DateTimeKind.Utc),99.99m);

        var orderId = await _handler.Handle(command,CancellationToken.None);
        Assert.NotEqual(Guid.Empty, orderId);
        await _orders.Received(1).AddAsync(Arg.Is<Order>(o => o.OrderId == orderId &&
            o.CustomerId == command.CustomerId && o.TotalAmount == command.TotalAmount), 
            Arg.Any<CancellationToken>());
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WhenTotalIsZero_ThrowsAndDoesNotSave()
    {
        var command = new CreateOrderCommand(Guid.NewGuid(),DateTime.UtcNow,0m);
        await Assert.ThrowsAsync<DomainException>(()=> _handler.Handle(command,CancellationToken.None));
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

}
