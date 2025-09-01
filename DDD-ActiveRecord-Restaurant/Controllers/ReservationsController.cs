using DDD_ActiveRecord_Restaurant.Services;
using Microsoft.AspNetCore.Mvc;

namespace DDD_ActiveRecord_Restaurant.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ReservationsController : ControllerBase
{
    private readonly ReservationService _service;

    public ReservationsController(ReservationService service)
    {
        _service = service;
    }

    [HttpPost]
    public IActionResult MakeReservation(string name, string phone, DateTime date, int tableNumber)
    {
        try
        {
            var reservation = _service.MakeReservation(name, phone, date, tableNumber);
            return Ok(reservation);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpDelete]
    public IActionResult CancelReservation(string customerName)
    {
        try
        {
            _service.CancelReservation(customerName);
            return NoContent();
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut]
    public IActionResult ChangeDate(string customerName, DateTime newDate)
    {
        try
        {
            _service.ChangeDate(customerName, newDate);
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
        var reservations = _service.GetReservations();
        return Ok(reservations);
    }
}
