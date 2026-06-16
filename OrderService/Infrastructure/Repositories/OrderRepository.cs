using System.Text.Json;
using MicroServices.OrderService.Domain.Entities;
using MicroServices.OrderService.Domain.Events;
using MicroServices.OrderService.Infrastructure.Data;
using MicroServices.SharedKernel.Domain.Events;
using MicroServices.SharedKernel.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace MicroServices.OrderService.Infrastructure.Repositories;

public interface IOrderRepository
{
    Task AddAsync(Order order, CancellationToken cancellationToken = default);
    Task<Order?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task UpdateAsync(Order order, CancellationToken cancellationToken = default);
}

public class OrderRepository : IOrderRepository
{
    private readonly OrderDbContext _dbContext;
    private readonly IEventStore _eventStore;

    public OrderRepository(OrderDbContext dbContext, IEventStore eventStore)
    {
        _dbContext = dbContext;
        _eventStore = eventStore;
    }

    public async Task AddAsync(Order order, CancellationToken cancellationToken = default)
    {
        var events = order.DomainEvents.Select(e => new StoredEvent
        {
            EventId = e.EventId,
            EventType = e.EventType,
            AggregateId = order.Id.ToString(),
            AggregateType = nameof(Order),
            EventData = JsonSerializer.Serialize(e),
            Version = order.Version,
            OccurredOn = e.OccurredOn
        }).ToList();

        await _eventStore.AppendEventsAsync(order.Id.ToString(), nameof(Order), events, cancellationToken);
    }

    public async Task<Order?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var events = await _eventStore.GetEventsAsync(id.ToString(), cancellationToken);
        if (!events.Any()) return null;

        var order = new Order();
        foreach (var @event in events)
        {
            var domainEvent = JsonSerializer.Deserialize<BaseEvent>(@event.EventData);
            if (domainEvent != null)
            {
                order.Apply(domainEvent);
            }
        }
        return order;
    }

    public async Task UpdateAsync(Order order, CancellationToken cancellationToken = default)
    {
        var events = order.DomainEvents.Select(e => new StoredEvent
        {
            EventId = e.EventId,
            EventType = e.EventType,
            AggregateId = order.Id.ToString(),
            AggregateType = nameof(Order),
            EventData = JsonSerializer.Serialize(e),
            Version = order.Version,
            OccurredOn = e.OccurredOn
        }).ToList();

        await _eventStore.AppendEventsAsync(order.Id.ToString(), nameof(Order), events, cancellationToken);
    }
}
