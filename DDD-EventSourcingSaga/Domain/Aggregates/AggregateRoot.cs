using DDD_DomainModelEventSourcing.Domain.Events;

namespace DDD_DomainModelEventSourcing.Domain.Aggregates;

public abstract class AggregateRoot
{
    private readonly List<IDomainEvent> _uncommittedEvents = new();

    public IEnumerable<IDomainEvent> GetUncommittedEvents() => _uncommittedEvents.AsReadOnly();
    public void ClearUncommittedEvents() => _uncommittedEvents.Clear();

    protected void AddEvent(IDomainEvent @event)
    {
        Apply(@event);
        _uncommittedEvents.Add(@event);
    }

    protected abstract void Apply(IDomainEvent @event);

    public static TAggregate Replay<TAggregate>(IEnumerable<IDomainEvent> history) where TAggregate : AggregateRoot, new()
    {
        var agg = new TAggregate();
        foreach (var e in history)
            agg.Apply(e);
        return agg;
    }
}
