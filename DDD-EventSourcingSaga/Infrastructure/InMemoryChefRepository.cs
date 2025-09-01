using DDD_DomainModelEventSourcing.Domain.Aggregates;
using DDD_DomainModelEventSourcing.Domain.Events;
using DDD_EventSourcingSaga.Domain.Aggregates;
using DDD_EventSourcingSaga.Domain.Events;
using DDD_EventSourcingSaga.Domain.Repositories;

namespace DDD_EventSourcingSaga.Infrastructure;

public class InMemoryChefRepository : IChefRepository
{
    private readonly List<IDomainEvent> _eventStore = new();

    public ChefAggregate GetById(string chefId)
    {
        var history = _eventStore.Where(e =>
            (e is ChefCreated c && c.ChefId == chefId) ||
            (e is TableBooked tb && tb.ChefId == chefId) ||
            (e is TableBookingCancelled tbc && tbc.ChefId == chefId)
        );

        return history.Any() ? AggregateRoot.Replay<ChefAggregate>(history) : null;
    }

    public IEnumerable<ChefAggregate> GetAll()
    {
        var ids = _eventStore.OfType<IChefEvent>()
            .Select(c => c.ChefId)
            .Distinct();

        return ids.Select(id =>
        {
            var history = _eventStore.Where(e =>
                (e is ChefCreated c && c.ChefId == id) ||
                (e is TableBooked tb && tb.ChefId == id) ||
                (e is TableBookingCancelled tbc && tbc.ChefId == id)
            );

            return AggregateRoot.Replay<ChefAggregate>(history);
        });
    }

    public void Save(ChefAggregate chef)
    {
        _eventStore.AddRange(chef.GetUncommittedEvents());
        chef.ClearUncommittedEvents();
    }
}
