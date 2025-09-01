using DDD_DomainModel_Restaurant.Domain.ValueObjects;
using DDD_DomainModelEventSourcing.Domain.Events;

namespace DDD_DomainModelEventSourcing.Domain.Aggregates;

public class ReservationAggregate : AggregateRoot
{
    public Guid Id { get; private set; }
    public string CustomerName { get; private set; }
    public Phone CustomerPhone { get; private set; }
    public ReservationDate Date { get; private set; }
    public int TableNumber { get; private set; }

    public static ReservationAggregate Create(string customerName, Phone phone, ReservationDate date, int tableNumber)
    {
        var reservation = new ReservationAggregate();
        var @event = new ReservationCreated(Guid.NewGuid(), customerName, phone, date, tableNumber);
        reservation.AddEvent(@event);
        return reservation;
    }

    public void ChangeDate(ReservationDate newDate)
    {
        var @event = new ReservationDateChanged(Id, newDate);
        AddEvent(@event);
    }

    public void ChangePhone(Phone newPhone)
    {
        var @event = new ReservationPhoneChanged(Id, newPhone);
        AddEvent(@event);
    }

    protected override void Apply(IDomainEvent @event)
    {
        switch (@event)
        {
            case ReservationCreated e:
                Id = e.Id;
                CustomerName = e.CustomerName;
                CustomerPhone = e.CustomerPhone;
                Date = e.Date;
                TableNumber = e.TableNumber;
                break;
            case ReservationDateChanged e:
                Date = e.NewDate;
                break;
            case ReservationPhoneChanged e:
                CustomerPhone = e.NewPhone;
                break;
        }
    }
}
