using DDD_DomainModelEventSourcing.Domain.Aggregates;
using DDD_DomainModelEventSourcing.Domain.Events;
using DDD_DomainModelEventSourcing.Domain.Repositories;
using DDD_EventSourcingSaga.Domain.Events;

namespace DDD_DomainModelEventSourcing.Infrastructure;

public class InMemoryReservationRepository : IReservationRepository
{
    private readonly List<IDomainEvent> _eventStore = new();

    public ReservationAggregate GetById(Guid id)
    {
        var history = _eventStore.Where(e => GetAggregateId(e) == id);
        return history.Any() ? AggregateRoot.Replay<ReservationAggregate>(history) : null;
    }

    public ReservationAggregate GetByCustomerName(string customerName)
    {
        var ids = _eventStore
            .OfType<IReservationEvent>()
            .Select(e => e.ReservationId)
            .Distinct();

        foreach (var id in ids)
        {
            var history = _eventStore.Where(e => GetAggregateId(e) == id);
            var reservation = AggregateRoot.Replay<ReservationAggregate>(history);

            if (reservation.CustomerName == customerName)
                return reservation;
        }

        return null;
    }

    public IEnumerable<ReservationAggregate> GetAll()
    {
        var ids = _eventStore
            .OfType<IReservationEvent>()
            .Select(e => e.ReservationId)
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
        ReservationCreated e => e.ReservationId,
        ReservationDateChanged e => e.ReservationId,
        ReservationPhoneChanged e => e.ReservationId,
        ReservationCancelled e => e.ReservationId,
        _ => Guid.Empty
    };
}