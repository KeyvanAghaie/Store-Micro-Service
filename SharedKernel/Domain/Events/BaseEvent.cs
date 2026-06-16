namespace MicroServices.SharedKernel.Domain.Events;

public abstract class BaseEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
    public string EventType => GetType().Name;
}

public interface IEventBus
{
    Task PublishAsync<T>(T @event, CancellationToken cancellationToken = default) where T : BaseEvent;
}

public interface IEventHandler<in T> where T : BaseEvent
{
    Task HandleAsync(T @event, CancellationToken cancellationToken = default);
}
