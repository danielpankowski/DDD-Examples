using DDD_DomainModel_Restaurant.Domain.Services;
using DDD_DomainModel_Restaurant.Domain.ValueObjects;
using DDD_DomainModel_Restaurant.Domain;

namespace DDD_DomainModel_Restaurant.Application;

public sealed class ReservationAppService
{
    private readonly List<ReservationAggregate> _reservations = new();
    private readonly ReservationDomainService _domainService = new();

    public ReservationAggregate MakeReservation(string customerName, string phone, DateTime date, int tableNumber)
    {
        _domainService.EnsureTableAvailable(_reservations, tableNumber, new ReservationDate(date));

        var reservation = new ReservationAggregate(customerName, new Phone(phone), new ReservationDate(date), tableNumber);
        _reservations.Add(reservation);
        return reservation;
    }

    public void ChangeDate(Guid id, DateTime newDate)
    {
        var reservation = _reservations.FirstOrDefault(r => r.Id == id)
            ?? throw new InvalidOperationException("Reservation not found.");

        reservation.ChangeDate(new ReservationDate(newDate));
    }

    public void ChangePhone(Guid id, string newPhone)
    {
        var reservation = _reservations.FirstOrDefault(r => r.Id == id)
            ?? throw new InvalidOperationException("Reservation not found.");

        reservation.ChangePhone(new Phone(newPhone));
    }

    public void Cancel(Guid id)
    {
        var reservation = _reservations.FirstOrDefault(r => r.Id == id);
        if (reservation != null)
            _reservations.Remove(reservation);
    }

    public IEnumerable<ReservationAggregate> GetAll() => _reservations;
}
