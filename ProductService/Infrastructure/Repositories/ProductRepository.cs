using System.Text.Json;
using MicroServices.ProductService.Domain.Entities;
using MicroServices.ProductService.Domain.Events;
using MicroServices.ProductService.Infrastructure.Data;
using MicroServices.SharedKernel.Domain.Events;
using MicroServices.SharedKernel.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace MicroServices.ProductService.Infrastructure.Repositories;

public interface IProductRepository
{
    Task AddAsync(Product product, CancellationToken cancellationToken = default);
    Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task UpdateAsync(Product product, CancellationToken cancellationToken = default);
}

public class ProductRepository : IProductRepository
{
    private readonly ProductDbContext _dbContext;
    private readonly IEventStore _eventStore;

    public ProductRepository(ProductDbContext dbContext, IEventStore eventStore)
    {
        _dbContext = dbContext;
        _eventStore = eventStore;
    }

    public async Task AddAsync(Product product, CancellationToken cancellationToken = default)
    {
        var events = product.DomainEvents.Select(e => new StoredEvent
        {
            EventId = e.EventId,
            EventType = e.EventType,
            AggregateId = product.Id.ToString(),
            AggregateType = nameof(Product),
            EventData = JsonSerializer.Serialize(e),
            Version = product.Version,
            OccurredOn = e.OccurredOn
        }).ToList();

        await _eventStore.AppendEventsAsync(product.Id.ToString(), nameof(Product), events, cancellationToken);
    }

    public async Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var events = await _eventStore.GetEventsAsync(id.ToString(), cancellationToken);
        if (!events.Any()) return null;

        var product = new Product();
        foreach (var @event in events)
        {
            var domainEvent = JsonSerializer.Deserialize<BaseEvent>(@event.EventData);
            if (domainEvent != null)
            {
                product.Apply(domainEvent);
            }
        }
        return product;
    }

    public async Task UpdateAsync(Product product, CancellationToken cancellationToken = default)
    {
        var events = product.DomainEvents.Select(e => new StoredEvent
        {
            EventId = e.EventId,
            EventType = e.EventType,
            AggregateId = product.Id.ToString(),
            AggregateType = nameof(Product),
            EventData = JsonSerializer.Serialize(e),
            Version = product.Version,
            OccurredOn = e.OccurredOn
        }).ToList();

        await _eventStore.AppendEventsAsync(product.Id.ToString(), nameof(Product), events, cancellationToken);
    }
}
