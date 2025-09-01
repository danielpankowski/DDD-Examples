namespace DDD_DomainModel_Restaurant.Domain.ValueObjects;

public class ReservationDate
{
    public DateTime Value { get; }

    public ReservationDate(DateTime value)
    {
        if (value < DateTime.Now)
            throw new InvalidOperationException("Cannot use past dates.");
        Value = value;
    }

    public ReservationDate ChangeDate(DateTime newDate)
    {
        return new ReservationDate(newDate);
    }
}
