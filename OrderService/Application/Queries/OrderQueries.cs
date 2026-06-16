using MicroServices.OrderService.Domain.Entities;
using MicroServices.SharedKernel.CQRS;

namespace MicroServices.OrderService.Application.Queries;

public record GetAllOrdersQuery : IQuery<List<OrderReadModel>>;

public record GetOrderByIdQuery : IQuery<OrderReadModel?>
{
    public Guid OrderId { get; init; }
}

public record GetOrdersByCustomerQuery : IQuery<List<OrderReadModel>>
{
    public Guid CustomerId { get; init; }
}

public record GetOrderItemsQuery : IQuery<List<OrderItemReadModel>>
{
    public Guid OrderId { get; init; }
}
