using MicroServices.SharedKernel.CQRS;

namespace MicroServices.OrderService.Application.Commands;

public record CreateOrderCommand : ICommand<Guid>
{
    public Guid CustomerId { get; init; }
    public List<OrderItemDto> Items { get; init; } = new();
    public string ShippingAddress { get; init; } = string.Empty;
}

public record ConfirmOrderCommand : ICommand<bool>
{
    public Guid OrderId { get; init; }
}

public record ShipOrderCommand : ICommand<bool>
{
    public Guid OrderId { get; init; }
    public string TrackingNumber { get; init; } = string.Empty;
}

public record DeliverOrderCommand : ICommand<bool>
{
    public Guid OrderId { get; init; }
}

public record CancelOrderCommand : ICommand<bool>
{
    public Guid OrderId { get; init; }
}

public record OrderItemDto
{
    public Guid ProductId { get; init; }
    public string ProductName { get; init; } = string.Empty;
    public int Quantity { get; init; }
    public decimal UnitPrice { get; init; }
}
