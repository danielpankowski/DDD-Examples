using DDD_DomainModelEventSourcing.Domain.Events;
using DDD_DomainModelEventSourcing.Domain.Repositories;
using DDD_EventSourcingOutbox.Domain.Entities;
using DDD_EventSourcingOutbox.Domain.Repositories;

namespace DDD_EventSourcingOutbox.Infrastructure.Presistence;

public class UnitOfWork
{
    public IReservationRepository Reservations { get; }
    public IOutboxRepository Outbox { get; }

    public UnitOfWork()
    {
        var eventStore = new List<IDomainEvent>();
        var outboxStore = new List<OutboxMessage>();

        Reservations = new InMemoryReservationRepository(eventStore);
        Outbox = new InMemoryOutboxRepository(outboxStore);
    }

    public void Commit()
    {
    }
}
