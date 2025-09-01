using DDD_DomainModelEventSourcing.Domain.Events;

namespace DDD_EventSourcingSaga.Domain.Events;

public interface IChefEvent : IDomainEvent
{
    string ChefId { get; }
}
