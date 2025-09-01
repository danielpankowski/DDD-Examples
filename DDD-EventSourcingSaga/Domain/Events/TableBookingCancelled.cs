namespace DDD_EventSourcingSaga.Domain.Events;

public record TableBookingCancelled
(
    string ChefId,
    Guid ReservationId
) : IChefEvent
{
    public DateTime OccurredOn => DateTime.UtcNow;
}
