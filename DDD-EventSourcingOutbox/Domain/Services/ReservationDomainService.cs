using DDD_DomainModel_Restaurant.Domain.ValueObjects;
using DDD_EventSourcingOutbox.Infrastructure.Presistence;

namespace DDD_DomainModel_Restaurant.Domain.Services;

public class ReservationDomainService(UnitOfWork uow)
{
    public void EnsureTableAvailable(int tableNumber, ReservationDate date)
    {
        var reservations = uow.Reservations.GetAll()
            .Where(r => r.TableNumber == tableNumber)
            .Where(r => r.Date.Value == date.Value);

        if (reservations.Any())
            throw new InvalidOperationException("Table already reserved at that time.");
    }
}
