namespace DDD_EventSourcingSaga.Domain.ValueObjects;

public record MaxTables
{
    public int Value { get; }

    public MaxTables(int value)
    {
        if(value <= 0) throw new ArgumentException("Max tables must be greater than zero.", nameof(value));
        Value = value;
    }

    public static implicit operator int(MaxTables m) => m.Value;
    public static implicit operator MaxTables(int value) => new MaxTables(value);
}