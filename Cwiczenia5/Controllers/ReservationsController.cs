using Microsoft.AspNetCore.Mvc;
using Cwiczenia5.Data;
using Cwiczenia5.Models;

namespace Cwiczenia5.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservationsController : ControllerBase
{
    // GET /api/reservations (z filtrowaniem)
    [HttpGet]
    public IActionResult GetReservations([FromQuery] DateTime? date, [FromQuery] string? status, [FromQuery] int? roomId)
    {
        var res = DataStore.Reservations.AsQueryable();

        if (date.HasValue) res = res.Where(r => r.Date.Date == date.Value.Date);
        if (!string.IsNullOrEmpty(status)) res = res.Where(r => r.Status.Equals(status, StringComparison.OrdinalIgnoreCase));
        if (roomId.HasValue) res = res.Where(r => r.RoomId == roomId.Value);

        return Ok(res.ToList());
    }

    // GET /api/reservations/{id}
    [HttpGet("{id}")]
    public IActionResult GetReservation(int id)
    {
        var res = DataStore.Reservations.FirstOrDefault(r => r.Id == id);
        if (res == null) return NotFound();
        return Ok(res);
    }

    // POST /api/reservations
    [HttpPost]
    public IActionResult AddReservation([FromBody] Reservation newRes)
    {
        var room = DataStore.Rooms.FirstOrDefault(r => r.Id == newRes.RoomId);
        if (room == null) return NotFound("Sala nie istnieje.");
        if (!room.IsActive) return BadRequest("Nie można zarezerwować nieaktywnej sali.");

        if (IsTimeOverlapping(newRes))
            return Conflict("Sala jest już zajęta w tym terminie.");

        newRes.Id = DataStore.Reservations.Any() ? DataStore.Reservations.Max(r => r.Id) + 1 : 1;
        DataStore.Reservations.Add(newRes);

        return CreatedAtAction(nameof(GetReservation), new { id = newRes.Id }, newRes);
    }

    // PUT /api/reservations/{id}
    [HttpPut("{id}")]
    public IActionResult UpdateReservation(int id, [FromBody] Reservation updatedRes)
    {
        var res = DataStore.Reservations.FirstOrDefault(r => r.Id == id);
        if (res == null) return NotFound();

        var room = DataStore.Rooms.FirstOrDefault(r => r.Id == updatedRes.RoomId);
        if (room == null || !room.IsActive) return BadRequest("Zła sala lub sala jest nieaktywna.");

        if (IsTimeOverlapping(updatedRes, idToIgnore: id))
            return Conflict("Sala jest już zajęta w tym terminie.");

        res.RoomId = updatedRes.RoomId;
        res.OrganizerName = updatedRes.OrganizerName;
        res.Topic = updatedRes.Topic;
        res.Date = updatedRes.Date;
        res.StartTime = updatedRes.StartTime;
        res.EndTime = updatedRes.EndTime;
        res.Status = updatedRes.Status;

        return Ok(res);
    }

    // DELETE /api/reservations/{id}
    [HttpDelete("{id}")]
    public IActionResult DeleteReservation(int id)
    {
        var res = DataStore.Reservations.FirstOrDefault(r => r.Id == id);
        if (res == null) return NotFound();

        DataStore.Reservations.Remove(res);
        return NoContent();
    }

    private bool IsTimeOverlapping(Reservation resToCheck, int? idToIgnore = null)
    {
        return DataStore.Reservations.Any(r => 
            r.RoomId == resToCheck.RoomId && 
            r.Date.Date == resToCheck.Date.Date && 
            r.Id != idToIgnore && 
            r.StartTime < resToCheck.EndTime && 
            r.EndTime > resToCheck.StartTime);
    }
}