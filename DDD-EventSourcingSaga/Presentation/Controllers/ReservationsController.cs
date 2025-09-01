using DDD_DomainModel_Restaurant.Domain.ValueObjects;
using DDD_EventSourcingSaga.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace DDD_EventSourcingSaga.Presentation.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ReservationsController : ControllerBase
{
    private readonly ReservationAppService _service;

    public ReservationsController(ReservationAppService service)
    {
        _service = service;
    }

    [HttpPost]
    public IActionResult MakeReservation(string name, string phone, DateTime date, int tableNumber, string chefId)
    {
        try
        {
            _service.MakeSpecialReservation(name, new Phone(phone), new ReservationDate(date), tableNumber, chefId);
            return Ok();
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut]
    public IActionResult ChangeDate(Guid id, DateTime newDate)
    {
        try
        {
            _service.ChangeDate(id, newDate);
            return Ok();
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet]
    public IActionResult GetReservations()
    {
        var reservations = _service.GetAll();
        return Ok(reservations);
    }
}
