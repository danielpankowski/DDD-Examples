namespace DDD_EventSourcingOutbox.Domain.Entities;

public sealed class OutboxMessage
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Type { get; private set; } = null!;
    public string Payload { get; private set; } = null!;
    public DateTime OccurredOn { get; private set; } = DateTime.UtcNow;
    public bool Processed { get; private set; } = false;

    public static OutboxMessage Create(string type, string payload)
    {
        return new OutboxMessage
        {
            Type = type,
            Payload = payload,
            OccurredOn = DateTime.UtcNow,
            Processed = false
        };
    }

    public void MarkAsProcessed() => Processed = true;
}
