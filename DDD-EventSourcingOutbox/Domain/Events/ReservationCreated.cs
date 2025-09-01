using DDD_DomainModel_Restaurant.Domain.ValueObjects;

namespace DDD_DomainModelEventSourcing.Domain.Events;

public record ReservationCreated
(
    Guid Id,
    string CustomerName,
    Phone CustomerPhone,
    ReservationDate Date,
    int TableNumber
) : IDomainEvent
{
    public DateTime OccurredOn { get; init; } = DateTime.UtcNow;
}
