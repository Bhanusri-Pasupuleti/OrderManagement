using OrderManagement.Domain.Common;
namespace OrderManagement.Domain.Orders;
public class Order
{
    public Guid OrderId { get; private set; }
    public Guid CustomerId { get; private set; }
    public DateTime OrderDate { get; private set; }
    public decimal TotalAmount { get; private set; }
    private Order() { } // For EF Core

    public static Order Create(Guid customerId, DateTime orderDate, decimal totalAmount)
    {
        if(customerId == Guid.Empty)
            throw new DomainException("Customer ID cannot be empty. An order must be associated with a valid customer.");
        if(orderDate ==default)
            throw new DomainException("Order date is required.");
        if(totalAmount <= 0)
            throw new DomainException("Total amount must be greater than zero.");
        
        return new Order
        {
            OrderId = Guid.CreateVersion7(),
            CustomerId = customerId,
            OrderDate = orderDate,
            TotalAmount = totalAmount
        };
       
    }
}