using DDD_DomainModel_Restaurant.Domain.ValueObjects;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace DDD_DomainModel_Restaurant.Domain;

public sealed class ReservationAggregate
{
    public Guid Id { get; private set; }
    public string CustomerName { get; private set; }
    public Phone CustomerPhone { get; private set; }
    public ReservationDate Date { get; private set; }
    public int TableNumber { get; private set; }

    // Konstruktor agregatu – pilnuje reguł biznesowych
    public ReservationAggregate(string customerName, Phone phone, ReservationDate date, int tableNumber)
    {
        if (string.IsNullOrWhiteSpace(customerName))
            throw new InvalidOperationException("Customer name is required.");

        Id = Guid.NewGuid();
        CustomerName = customerName;
        CustomerPhone = phone;
        Date = date;
        TableNumber = tableNumber;
    }

    public void ChangeDate(ReservationDate newDate)
    {
        Date = newDate;
    }

    public void ChangePhone(Phone newPhone)
    {
        CustomerPhone = newPhone ?? throw new InvalidOperationException("Phone is required.");
    }
}
