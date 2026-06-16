namespace MicroServices.SharedKernel.Infrastructure.Data;

public class StoredEvent
{
    public Guid EventId { get; set; }
    public string EventType { get; set; } = string.Empty;
    public string AggregateId { get; set; } = string.Empty;
    public string AggregateType { get; set; } = string.Empty;
    public string EventData { get; set; } = string.Empty;
    public int Version { get; set; }
    public DateTime OccurredOn { get; set; }
}

public interface IEventStore
{
    Task AppendEventsAsync(string aggregateId, string aggregateType, IEnumerable<StoredEvent> events, CancellationToken cancellationToken = default);
    Task<List<StoredEvent>> GetEventsAsync(string aggregateId, CancellationToken cancellationToken = default);
}
