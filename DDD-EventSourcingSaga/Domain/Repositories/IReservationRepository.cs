using DDD_DomainModelEventSourcing.Domain.Aggregates;

namespace DDD_DomainModelEventSourcing.Domain.Repositories;

public interface IReservationRepository
{
    IEnumerable<ReservationAggregate> GetAll();
    ReservationAggregate GetByCustomerName(string customerName);
    ReservationAggregate GetById(Guid id);
    void Save(ReservationAggregate aggregate);
}
