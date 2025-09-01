using DDD_DomainModel_Restaurant.Domain.ValueObjects;
using DDD_EventSourcingSaga.Domain.Events;

namespace DDD_DomainModelEventSourcing.Domain.Events;

public record ReservationDateChanged
(
    Guid ReservationId, 
    ReservationDate NewDate
) : IReservationEvent
{
    public DateTime OccurredOn { get; init; } = DateTime.UtcNow;
}