using MicroServices.SharedKernel.Domain.Entities;
using MicroServices.SharedKernel.Domain.Events;
using MicroServices.OrderService.Domain.Events;

namespace MicroServices.OrderService.Domain.Entities;

public class Order : AggregateRoot
{
    public Guid Id { get; private set; }
    public Guid CustomerId { get; private set; }
    public List<OrderItem> Items { get; private set; } = new();
    public decimal TotalAmount { get; private set; }
    public string Status { get; private set; } = string.Empty;
    public DateTime OrderDate { get; private set; }
    public string ShippingAddress { get; private set; } = string.Empty;

    internal Order() { }

    public static Order Create(Guid customerId, List<OrderItem> items, string shippingAddress)
    {
        var order = new Order();
        var @event = new OrderCreatedEvent
        {
            OrderId = Guid.NewGuid(),
            CustomerId = customerId,
            Items = items.Select(i => new OrderItemData
            {
                ProductId = i.ProductId,
                ProductName = i.ProductName,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice
            }).ToList(),
            ShippingAddress = shippingAddress,
            TotalAmount = items.Sum(i => i.Quantity * i.UnitPrice)
        };
        order.Apply(@event);
        return order;
    }

    public void Confirm()
    {
        if (Status != "Pending")
            throw new InvalidOperationException("Only pending orders can be confirmed");

        var @event = new OrderConfirmedEvent
        {
            OrderId = Id
        };
        Apply(@event);
    }

    public void Ship(string trackingNumber)
    {
        if (Status != "Confirmed")
            throw new InvalidOperationException("Only confirmed orders can be shipped");

        var @event = new OrderShippedEvent
        {
            OrderId = Id,
            TrackingNumber = trackingNumber
        };
        Apply(@event);
    }

    public void Deliver()
    {
        if (Status != "Shipped")
            throw new InvalidOperationException("Only shipped orders can be delivered");

        var @event = new OrderDeliveredEvent
        {
            OrderId = Id
        };
        Apply(@event);
    }

    public void Cancel()
    {
        if (Status == "Delivered")
            throw new InvalidOperationException("Delivered orders cannot be cancelled");

        var @event = new OrderCancelledEvent
        {
            OrderId = Id
        };
        Apply(@event);
    }

    protected override void When(BaseEvent @event)
    {
        switch (@event)
        {
            case OrderCreatedEvent e:
                Id = e.OrderId;
                CustomerId = e.CustomerId;
                Items = e.Items.Select(i => new OrderItem
                {
                    ProductId = i.ProductId,
                    ProductName = i.ProductName,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice
                }).ToList();
                ShippingAddress = e.ShippingAddress;
                TotalAmount = e.TotalAmount;
                Status = "Pending";
                OrderDate = DateTime.UtcNow;
                break;
            case OrderConfirmedEvent:
                Status = "Confirmed";
                break;
            case OrderShippedEvent:
                Status = "Shipped";
                break;
            case OrderDeliveredEvent:
                Status = "Delivered";
                break;
            case OrderCancelledEvent:
                Status = "Cancelled";
                break;
        }
    }
}

public class OrderItem
{
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}
