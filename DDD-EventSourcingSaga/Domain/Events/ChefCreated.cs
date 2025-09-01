using DDD_DomainModelEventSourcing.Domain.Events;
using DDD_EventSourcingSaga.Domain.ValueObjects;

namespace DDD_EventSourcingSaga.Domain.Events;

public record ChefCreated
(
    string ChefId,
    MaxTables MaxTables
) : IChefEvent
{
    public DateTime OccurredOn => throw new NotImplementedException();
}
