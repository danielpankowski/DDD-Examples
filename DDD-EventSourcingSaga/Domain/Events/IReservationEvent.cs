using DDD_DomainModelEventSourcing.Domain.Events;

namespace DDD_EventSourcingSaga.Domain.Events;

public interface IReservationEvent : IDomainEvent
{
    Guid ReservationId { get; }
}
