using DDD_DomainModel_Restaurant.Domain.ValueObjects;
using DDD_EventSourcingSaga.Domain.Events;

namespace DDD_DomainModelEventSourcing.Domain.Events;

public record ReservationCreated
(
    Guid ReservationId,
    string CustomerName,
    Phone CustomerPhone,
    ReservationDate Date,
    int TableNumber
) : IReservationEvent
{
    public DateTime OccurredOn { get; init; } = DateTime.UtcNow;
}
