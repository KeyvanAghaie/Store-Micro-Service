using System.Text.Json;
using MicroServices.SharedKernel.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace MicroServices.ProductService.Infrastructure.Data;

public class EventStore : IEventStore
{
    private readonly ProductDbContext _dbContext;

    public EventStore(ProductDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AppendEventsAsync(string aggregateId, string aggregateType, IEnumerable<StoredEvent> events, CancellationToken cancellationToken = default)
    {
        await _dbContext.StoredEvents.AddRangeAsync(events, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<List<StoredEvent>> GetEventsAsync(string aggregateId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.StoredEvents
            .Where(e => e.AggregateId == aggregateId)
            .OrderBy(e => e.Version)
            .ToListAsync(cancellationToken);
    }
}
