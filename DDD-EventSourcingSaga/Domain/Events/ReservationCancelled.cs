using DDD_DomainModelEventSourcing.Domain.Events;

namespace DDD_EventSourcingSaga.Domain.Events;

public record ReservationCancelled(Guid ReservationId) : IReservationEvent
{
    public DateTime OccurredOn => DateTime.UtcNow;
}
