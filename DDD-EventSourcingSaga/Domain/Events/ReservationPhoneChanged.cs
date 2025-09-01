using DDD_DomainModel_Restaurant.Domain.ValueObjects;
using DDD_EventSourcingSaga.Domain.Events;

namespace DDD_DomainModelEventSourcing.Domain.Events;

public record ReservationPhoneChanged
(
    Guid ReservationId,
    Phone NewPhone
) : IReservationEvent
{
    public DateTime OccurredOn => throw new NotImplementedException();
}

