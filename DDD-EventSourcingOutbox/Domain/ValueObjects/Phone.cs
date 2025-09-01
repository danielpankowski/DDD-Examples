namespace DDD_DomainModel_Restaurant.Domain.ValueObjects;

public class Phone
{
    public string Number { get; }

    public Phone(string number)
    {
        if (string.IsNullOrWhiteSpace(number))
            throw new InvalidOperationException("Phone is required.");

        Number = number;
    }

    // Można dodać walidację formatu numeru
    public override string ToString() => Number;
}