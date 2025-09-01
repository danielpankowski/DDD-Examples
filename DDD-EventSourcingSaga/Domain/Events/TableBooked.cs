namespace DDD_EventSourcingSaga.Domain.Events;

public record TableBooked
(
    string ChefId,
    Guid ReservationId
) : IChefEvent
{
    public DateTime OccurredOn => DateTime.UtcNow;
}
