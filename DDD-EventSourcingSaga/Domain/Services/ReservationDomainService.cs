using DDD_DomainModel_Restaurant.Domain.ValueObjects;
using DDD_DomainModelEventSourcing.Domain.Repositories;

namespace DDD_DomainModel_Restaurant.Domain.Services;

public class ReservationDomainService(IReservationRepository _repository)
{
    public void EnsureTableAvailable(int tableNumber, ReservationDate date)
    {
        var reservations = _repository.GetAll()
            .Where(r => r.TableNumber == tableNumber)
            .Where(r => r.Date.Value == date.Value)
            .Where(r => !r.IsCancelled);

        if (reservations.Any())
            throw new InvalidOperationException("Table already reserved at that time.");
    }
}
