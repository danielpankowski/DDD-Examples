namespace DDD_ActiveRecord_Restaurant.Models;

public sealed class Reservation
{
    public Guid Id { get; private set; }
    public string CustomerName { get; private set; }
    public string PhoneNumber { get; private set; }
    public DateTime Date { get; private set; }
    public int NumberOfGuests { get; private set; }

    public Reservation(string customerName, string phone, DateTime date, int tableNumber)
    {
        if(string.IsNullOrWhiteSpace(customerName))
            throw new ArgumentException("Customer name cannot be empty.", nameof(customerName));

        if(date < DateTime.Now)
            throw new ArgumentException("Reservation date cannot be in the past.", nameof(date));

        Id = Guid.NewGuid();
        CustomerName = customerName;
        PhoneNumber = phone;
        Date = date;
        NumberOfGuests = tableNumber;
    }

    public void ChangeDate(DateTime newDate)
    {
        if (newDate < DateTime.Now)
            throw new ArgumentException("Reservation date cannot be in the past.", nameof(newDate));

        Date = newDate;
    }
}
