using DDD_DomainModel_Restaurant.Domain.Services;
using DDD_DomainModel_Restaurant.Domain.ValueObjects;
using DDD_DomainModelEventSourcing.Domain.Aggregates;
using DDD_DomainModelEventSourcing.Domain.Repositories;
using DDD_EventSourcingSaga.Domain.Repositories;

namespace DDD_EventSourcingSaga.Application.Sagas;

public class SpecialChefReservationSaga
{
    private readonly IReservationRepository _reservations;
    private readonly IChefRepository _chefs;
    private readonly ReservationDomainService _reservationDomainService;

    public SpecialChefReservationSaga(IReservationRepository reservations, IChefRepository chefs, 
        ReservationDomainService reservationDomainService)
    {
        _reservations = reservations;
        _chefs = chefs;
        _reservationDomainService = reservationDomainService;
    }

    public void HandleReservation(string customerName, Phone phone, ReservationDate date, int tableNumber, string chefId)
    {
        // 1️⃣ Sprawdzenie czy rezerwacja już istnieje
        var existingReservation = _reservations.GetByCustomerName(customerName);
        if (existingReservation is not null && !existingReservation.IsCancelled)
            throw new InvalidOperationException("Reservation already exists");

        _reservationDomainService.EnsureTableAvailable(tableNumber, date);

        ReservationAggregate reservation = null;

        try
        {
            // 2️⃣ Tworzymy rezerwację (BookTable)
            reservation = ReservationAggregate.Create(customerName, phone, date, tableNumber);
            _reservations.Save(reservation);

            // 3️⃣ Rezerwujemy kucharza
            var chef = _chefs.GetById(chefId) ?? throw new InvalidOperationException("Chef not found");

            if (!chef.TryBookTable(reservation.Id))
            {
                // Kompensacja: anulowanie rezerwacji
                throw new InvalidOperationException("[Saga] Chef full, reservation canceled");
            }
            else
            {
                _chefs.Save(chef);
                Console.WriteLine("[Saga] Reservation + Chef booking successful");
            }
        }
        catch (Exception ex)
        {
            // Kompensacja w przypadku jakiegokolwiek błędu
            if (reservation != null && !reservation.IsCancelled)
            {
                reservation.Cancel();
                _reservations.Save(reservation);
                Console.WriteLine("[Saga] Exception occurred, reservation cancelled: " + ex.Message);
            }
            throw; // opcjonalnie przekaż wyjątek dalej
        }
    }
}
