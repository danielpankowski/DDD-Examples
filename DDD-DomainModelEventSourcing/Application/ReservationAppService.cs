using DDD_DomainModel_Restaurant.Domain.Services;
using DDD_DomainModel_Restaurant.Domain.ValueObjects;
using DDD_DomainModelEventSourcing.Domain.Aggregates;
using DDD_DomainModelEventSourcing.Domain.Repositories;

namespace DDD_DomainModel_Restaurant.Application;

public sealed class ReservationAppService(ReservationDomainService _domainService, IReservationRepository _repository)
{
    public ReservationAggregate MakeReservation(string customerName, string phone, DateTime date, int tableNumber)
    {
        var reservationDate = new ReservationDate(date);

        _domainService.EnsureTableAvailable(tableNumber, reservationDate);

        var reservation = ReservationAggregate.Create(customerName, new Phone(phone), reservationDate, tableNumber);

        _repository.Save(reservation);

        return reservation;
    }

    public void ChangeDate(Guid reservationId, DateTime newDate)
    {
        var reservation = _repository.GetById(reservationId)
            ?? throw new InvalidOperationException("Reservation not found");

        reservation.ChangeDate(new ReservationDate(newDate));
        _repository.Save(reservation);
    }

    public void ChangePhone(Guid reservationId, string newPhone)
    {
        var reservation = _repository.GetById(reservationId)
            ?? throw new InvalidOperationException("Reservation not found");

        reservation.ChangePhone(new Phone(newPhone));
        _repository.Save(reservation);
    }

    public IEnumerable<ReservationAggregate> GetAll() => _repository.GetAll();
}
