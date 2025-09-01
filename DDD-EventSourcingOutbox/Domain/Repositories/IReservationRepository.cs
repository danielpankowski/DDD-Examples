using DDD_DomainModelEventSourcing.Domain.Aggregates;

namespace DDD_DomainModelEventSourcing.Domain.Repositories;

public interface IReservationRepository
{
    IEnumerable<ReservationAggregate> GetAll();
    ReservationAggregate GetById(Guid id);
    void Save(ReservationAggregate aggregate);
}
