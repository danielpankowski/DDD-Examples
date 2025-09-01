using DDD_EventSourcingSaga.Domain.Aggregates;

namespace DDD_EventSourcingSaga.Domain.Repositories;

public interface IChefRepository
{
    ChefAggregate GetById(string chefId);
    IEnumerable<ChefAggregate> GetAll();
    void Save(ChefAggregate chef);
}
