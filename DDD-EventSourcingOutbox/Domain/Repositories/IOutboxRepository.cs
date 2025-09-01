using DDD_EventSourcingOutbox.Domain.Entities;

namespace DDD_EventSourcingOutbox.Domain.Repositories;

public interface IOutboxRepository
{
    void Save(OutboxMessage message);
    IEnumerable<OutboxMessage> GetUnprocessed();
}
