using DDD_ActiveRecord_Restaurant.Models;

namespace DDD_ActiveRecord_Restaurant.Services;

public class ReservationService
{
    private readonly List<Reservation> _reservations = new();

    public Reservation MakeReservation(string customerName, string phone, DateTime date, int tableNumber)
    {
        if(_reservations.Any(r => r.Date == date && r.PhoneNumber == phone))
            throw new InvalidOperationException("You already have a reservation for this date and time.");

        var reservation = new Reservation(customerName, phone, date, tableNumber);
        _reservations.Add(reservation);
        return reservation;
    }

    public void ChangeDate(string customerName, DateTime newDate)
    {
        var reservation = _reservations.FirstOrDefault(r => r.CustomerName.ToLower().Equals(customerName.ToLower()));
        if (reservation is null)
            throw new InvalidOperationException($"Reservation for {customerName} not found");

        reservation.ChangeDate(newDate);
    }

    public void CancelReservation(string customerName)
    {
        var reservation = _reservations.FirstOrDefault(r => r.CustomerName.ToLower().Equals(customerName.ToLower()));
        if (reservation is null)
            throw new InvalidOperationException($"Reservation for {customerName} not found");

        _reservations.Remove(reservation);
    }

    public IEnumerable<Reservation> GetReservations() => _reservations;
}
