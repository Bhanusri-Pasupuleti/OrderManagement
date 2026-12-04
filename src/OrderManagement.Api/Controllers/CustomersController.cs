using MediatR;
using Microsoft.AspNetCore.Mvc;
using OrderManagement.Application.Customers.Commands.CreateCustomer;
using OrderManagement.Application.Customers.Queries.GetCustomerById;
using OrderManagement.Application.Orders;
using OrderManagement.Application.Orders.Queries.GetOrdersByCustomerId;

namespace OrderManagement.Api.Controllers;

[ApiController]
[Route("api/customers")]
public class CustomersController : ControllerBase
{
   private readonly ISender _sender;

   public CustomersController(ISender sender)
   {
       _sender = sender;
   }
   
   [HttpPost]
   [ProducesResponseType(StatusCodes.Status201Created)]
   [ProducesResponseType(StatusCodes.Status400BadRequest)]
   public async Task<IActionResult> CreateCustomer(CreateCustomerCommand command,CancellationToken cancellationToken)
   {
       var customerId = await _sender.Send(command, cancellationToken);
       return CreatedAtAction(nameof(GetCustomerById), new { customerId }, new {customerId});
   }

   [HttpGet("{customerId:guid}")]
   [ProducesResponseType(StatusCodes.Status200OK)]
   [ProducesResponseType(StatusCodes.Status404NotFound)]
   public async Task<ActionResult<CustomerDto>> GetCustomerById(Guid customerId, CancellationToken cancellationToken)
   {
       var customer = await _sender.Send(new GetCustomerByIdQuery(customerId), cancellationToken);
       if (customer == null)
           return NotFound();
       
       return Ok(customer);
   }

   [HttpGet("{customerId:guid}/orders")]
   [ProducesResponseType(StatusCodes.Status200OK)]
   [ProducesResponseType(StatusCodes.Status404NotFound)]
   public async Task<ActionResult<IReadOnlyList<OrderDto>>> GetOrdersByCustomerId(Guid customerId,CancellationToken cancellationToken)
   {
       var orders = await _sender.Send(new GetOrdersByCustomerIdQuery(customerId),cancellationToken);

       if(orders == null)
          return NotFound();

       return Ok(orders);        
   }
}