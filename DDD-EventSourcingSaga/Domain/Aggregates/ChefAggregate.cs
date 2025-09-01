using DDD_DomainModelEventSourcing.Domain.Aggregates;
using DDD_DomainModelEventSourcing.Domain.Events;
using DDD_EventSourcingSaga.Domain.Events;
using DDD_EventSourcingSaga.Domain.ValueObjects;

namespace DDD_EventSourcingSaga.Domain.Aggregates;

public sealed class ChefAggregate : AggregateRoot
{
    public string ChefId { get; set; }
    public MaxTables MaxTables { get; set; }
    private readonly List<Guid> _bookedTables = new();

    public static ChefAggregate Create(string chefId, int maxTables)
    {
        var chef = new ChefAggregate();
        chef.AddEvent(new ChefCreated(chefId, maxTables));
        return chef;
    }

    public bool TryBookTable(Guid reservationId)
    {
        if (_bookedTables.Count >= MaxTables)
        {
            return false;
        }

        AddEvent(new TableBooked(ChefId, reservationId));
        return true;
    }

    public void CancelBooking(Guid reservationId)
    {
        if (_bookedTables.Contains(reservationId))
        {
            AddEvent(new TableBookingCancelled(ChefId, reservationId));
        }
    }

    protected override void Apply(IDomainEvent @event)
    {
        switch (@event)
        {
            case ChefCreated e:
                ChefId = e.ChefId;
                MaxTables = e.MaxTables;
                break;
            case TableBooked e:
                _bookedTables.Add(e.ReservationId);
                break;
            case TableBookingCancelled e:
                _bookedTables.Remove(e.ReservationId);
                break;
        }
    }

    public IReadOnlyList<Guid> GetBookedTables() => _bookedTables.AsReadOnly();
}
