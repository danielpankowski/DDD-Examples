using DDD_DomainModel_Restaurant.Domain.Services;
using DDD_DomainModel_Restaurant.Domain.ValueObjects;
using DDD_DomainModelEventSourcing.Domain.Aggregates;
using DDD_EventSourcingOutbox.Domain.Entities;
using DDD_EventSourcingOutbox.Infrastructure.Presistence;

namespace DDD_DomainModel_Restaurant.Application;

public sealed class ReservationAppService(ReservationDomainService _domainService, UnitOfWork _uow)
{
    public ReservationAggregate MakeReservation(string customerName, string phone, DateTime date, int tableNumber)
    {
        var reservationDate = new ReservationDate(date);

        _domainService.EnsureTableAvailable(tableNumber, reservationDate);

        var reservation = ReservationAggregate.Create(customerName, new Phone(phone), reservationDate, tableNumber);
        var outboxMessage = OutboxMessage.Create("Reservation", "Reservation Created");

        _uow.Reservations.Save(reservation);
        _uow.Outbox.Save(outboxMessage);
        _uow.Commit();

        return reservation;
    }

    public void ChangeDate(Guid reservationId, DateTime newDate)
    {
        var reservation = _uow.Reservations.GetById(reservationId)
            ?? throw new InvalidOperationException("Reservation not found");

        reservation.ChangeDate(new ReservationDate(newDate));
        _uow.Reservations.Save(reservation);
    }

    public void ChangePhone(Guid reservationId, string newPhone)
    {
        var reservation = _uow.Reservations.GetById(reservationId)
            ?? throw new InvalidOperationException("Reservation not found");

        reservation.ChangePhone(new Phone(newPhone));
        _uow.Reservations.Save(reservation);
    }

    public IEnumerable<ReservationAggregate> GetAll() => _uow.Reservations.GetAll();
}
