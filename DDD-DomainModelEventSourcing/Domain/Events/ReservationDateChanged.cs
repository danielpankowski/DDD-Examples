using DDD_DomainModel_Restaurant.Domain.ValueObjects;

namespace DDD_DomainModelEventSourcing.Domain.Events;

public record ReservationDateChanged
(
    Guid ReservationId, 
    ReservationDate NewDate
) : IDomainEvent
{
    public DateTime OccurredOn { get; init; } = DateTime.UtcNow;
}