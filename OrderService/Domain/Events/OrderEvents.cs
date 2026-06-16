using MicroServices.SharedKernel.Domain.Events;

namespace MicroServices.OrderService.Domain.Events;

public class OrderCreatedEvent : BaseEvent
{
    public Guid OrderId { get; set; }
    public Guid CustomerId { get; set; }
    public List<OrderItemData> Items { get; set; } = new();
    public decimal TotalAmount { get; set; }
    public string ShippingAddress { get; set; } = string.Empty;
}

public class OrderConfirmedEvent : BaseEvent
{
    public Guid OrderId { get; set; }
}

public class OrderShippedEvent : BaseEvent
{
    public Guid OrderId { get; set; }
    public string TrackingNumber { get; set; } = string.Empty;
}

public class OrderDeliveredEvent : BaseEvent
{
    public Guid OrderId { get; set; }
}

public class OrderCancelledEvent : BaseEvent
{
    public Guid OrderId { get; set; }
}

public class OrderItemData
{
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}
