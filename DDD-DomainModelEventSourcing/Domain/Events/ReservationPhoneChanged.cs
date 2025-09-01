using DDD_DomainModel_Restaurant.Domain.ValueObjects;

namespace DDD_DomainModelEventSourcing.Domain.Events;

public record ReservationPhoneChanged
(
    Guid ReservationId,
    Phone NewPhone
) : IDomainEvent
{
    public DateTime OccurredOn => throw new NotImplementedException();
}

