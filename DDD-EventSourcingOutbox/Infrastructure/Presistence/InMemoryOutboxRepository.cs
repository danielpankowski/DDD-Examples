using DDD_EventSourcingOutbox.Domain.Entities;
using DDD_EventSourcingOutbox.Domain.Repositories;

namespace DDD_EventSourcingOutbox.Infrastructure.Presistence;

public sealed class InMemoryOutboxRepository : IOutboxRepository
{
    private readonly List<OutboxMessage> _outbox = new();

    public InMemoryOutboxRepository(List<OutboxMessage> outbox)
    {
        _outbox = outbox;
    }

    public IEnumerable<OutboxMessage> GetUnprocessed()
    {
        return _outbox.Where(m => !m.Processed);
    }

    public void Save(OutboxMessage message)
    {
        _outbox.Add(message);
    }
}
