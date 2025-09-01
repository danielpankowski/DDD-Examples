using DDD_DomainModel_Restaurant.Domain.Services;
using DDD_DomainModel_Restaurant.Domain.ValueObjects;
using DDD_DomainModelEventSourcing.Domain.Aggregates;
using DDD_DomainModelEventSourcing.Domain.Repositories;
using DDD_EventSourcingSaga.Application.Sagas;
using DDD_EventSourcingSaga.Domain.Repositories;

namespace DDD_EventSourcingSaga.Application.Services;

public sealed class ReservationAppService(ReservationDomainService _domainService, IReservationRepository _reservations, IChefRepository _chefs)
{
    public void MakeSpecialReservation(string customerName,
        Phone phone, ReservationDate date, int tableNumber, string chefId)
    {
        var saga = new SpecialChefReservationSaga(_reservations, _chefs, _domainService);

        try
        {
            saga.HandleReservation(customerName, phone, date, tableNumber, chefId);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[AppService] Exception during reservation: {ex.Message}");
            throw;
        }
    }

    public void ChangeDate(Guid reservationId, DateTime newDate)
    {
        var reservation = _reservations.GetById(reservationId)
            ?? throw new InvalidOperationException("Reservation not found");

        reservation.ChangeDate(new ReservationDate(newDate));
        _reservations.Save(reservation);
    }

    public void ChangePhone(Guid reservationId, string newPhone)
    {
        var reservation = _reservations.GetById(reservationId)
            ?? throw new InvalidOperationException("Reservation not found");

        reservation.ChangePhone(new Phone(newPhone));
        _reservations.Save(reservation);
    }

    public IEnumerable<ReservationAggregate> GetAll() => _reservations.GetAll();
}
