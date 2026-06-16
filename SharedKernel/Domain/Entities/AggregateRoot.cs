using MicroServices.SharedKernel.Domain.Events;

namespace MicroServices.SharedKernel.Domain.Entities;

public abstract class AggregateRoot
{
    private readonly List<BaseEvent> _domainEvents = new();
    public IReadOnlyCollection<BaseEvent> DomainEvents => _domainEvents.AsReadOnly();
    public int Version { get; protected set; }

    protected void AddDomainEvent(BaseEvent domainEvent)
    {
        _domainEvents.Add(domainEvent);
    }

    public void ClearDomainEvents()
    {
        _domainEvents.Clear();
    }

    public void Apply(BaseEvent @event)
    {
        When(@event);
        Version++;
        AddDomainEvent(@event);
    }

    protected abstract void When(BaseEvent @event);
}
