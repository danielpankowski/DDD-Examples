using DDD_DomainModel_Restaurant.Domain.ValueObjects;

namespace DDD_DomainModel_Restaurant.Domain.Services;

public class ReservationDomainService
{
    public void EnsureTableAvailable(IEnumerable<ReservationAggregate> reservations, int tableNumber, ReservationDate date)
    {
        if (reservations.Any(r => r.TableNumber == tableNumber && r.Date.Value == date.Value))
            throw new InvalidOperationException("Table already reserved at that time.");
    }
}
