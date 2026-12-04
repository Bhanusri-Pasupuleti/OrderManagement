using MediatR;
using Microsoft.AspNetCore.Mvc;
using OrderManagement.Application.Orders.Commands.CreateOrder;
using OrderManagement.Domain.Orders;

namespace OrderManagement.Api.Controllers;

[ApiController]
[Route("api/orders")]
public class OrdersController : ControllerBase
{
    private readonly ISender _sender;
    public OrdersController(ISender sender)
    {
        _sender =sender;
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(CreateOrderCommand command,CancellationToken cancellationToken)
    {
        var orderId= await _sender.Send(command,cancellationToken);
        return CreatedAtAction(nameof(CustomersController.GetOrdersByCustomerId),
        "Customers", new {customerId = command.CustomerId},new {orderId});
    }
}