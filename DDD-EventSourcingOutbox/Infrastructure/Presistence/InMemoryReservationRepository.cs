using DDD_DomainModelEventSourcing.Domain.Aggregates;
using DDD_DomainModelEventSourcing.Domain.Events;
using DDD_DomainModelEventSourcing.Domain.Repositories;

namespace DDD_EventSourcingOutbox.Infrastructure.Presistence;

public class InMemoryReservationRepository : IReservationRepository
{
    private readonly List<IDomainEvent> _eventStore = new();

    public InMemoryReservationRepository(List<IDomainEvent> eventStore)
    {
        _eventStore = eventStore;
    }

    public ReservationAggregate GetById(Guid id)
    {
        var history = _eventStore.Where(e => GetAggregateId(e) == id);
        return history.Any() ? AggregateRoot.Replay<ReservationAggregate>(history) : null;
    }

    public IEnumerable<ReservationAggregate> GetAll()
    {
        var ids = _eventStore
            .OfType<ReservationCreated>()
            .Select(e => e.Id)
            .Distinct();

        return ids.Select(id =>
        {
            var history = _eventStore.Where(e => GetAggregateId(e) == id);
            return AggregateRoot.Replay<ReservationAggregate>(history);
        });
    }

    public void Save(ReservationAggregate aggregate)
    {
        _eventStore.AddRange(aggregate.GetUncommittedEvents());
        aggregate.ClearUncommittedEvents();
    }

    private Guid GetAggregateId(IDomainEvent @event) => @event switch
    {
        ReservationCreated e => e.Id,
        ReservationDateChanged e => e.ReservationId,
        ReservationPhoneChanged e => e.ReservationId,
        _ => Guid.Empty
    };
}