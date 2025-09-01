namespace DDD_DomainModelEventSourcing.Domain.Events;

public interface IDomainEvent
{
    DateTime OccurredOn { get; }
}