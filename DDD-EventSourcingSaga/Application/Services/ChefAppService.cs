using DDD_EventSourcingSaga.Domain.Aggregates;
using DDD_EventSourcingSaga.Domain.Repositories;

namespace DDD_EventSourcingSaga.Application.Services;

public class ChefAppService(IChefRepository chefRepository)
{
    public void CreateChef(string name, int maxTables)
    {
        var chef = ChefAggregate.Create(name, maxTables);
        chefRepository.Save(chef);
    }
}
