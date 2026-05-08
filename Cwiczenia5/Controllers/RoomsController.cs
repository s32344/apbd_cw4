using Microsoft.AspNetCore.Mvc;
using Cwiczenia5.Data;
using Cwiczenia5.Models;

namespace Cwiczenia5.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomsController : ControllerBase
{
    // GET /api/rooms (z obsługą filtrowania przez Query String)
    [HttpGet]
    public IActionResult GetRooms([FromQuery] int? minCapacity, [FromQuery] bool? hasProjector, [FromQuery] bool? activeOnly)
    {
        var rooms = DataStore.Rooms.AsQueryable();

        if (minCapacity.HasValue) rooms = rooms.Where(r => r.Capacity >= minCapacity.Value);
        if (hasProjector.HasValue) rooms = rooms.Where(r => r.HasProjector == hasProjector.Value);
        if (activeOnly.HasValue && activeOnly.Value) rooms = rooms.Where(r => r.IsActive);

        return Ok(rooms.ToList());
    }

    // GET /api/rooms/{id}
    [HttpGet("{id}")]
    public IActionResult GetRoom(int id)
    {
        var room = DataStore.Rooms.FirstOrDefault(r => r.Id == id);
        if (room == null) return NotFound($"Sala o ID {id} nie istnieje.");
        return Ok(room);
    }

    // GET /api/rooms/building/{buildingCode}
    [HttpGet("building/{buildingCode}")]
    public IActionResult GetRoomsByBuilding(string buildingCode)
    {
        var rooms = DataStore.Rooms.Where(r => r.BuildingCode.Equals(buildingCode, StringComparison.OrdinalIgnoreCase)).ToList();
        return Ok(rooms);
    }

    // POST /api/rooms
    [HttpPost]
    public IActionResult AddRoom([FromBody] Room newRoom)
    {
        newRoom.Id = DataStore.Rooms.Any() ? DataStore.Rooms.Max(r => r.Id) + 1 : 1;
        DataStore.Rooms.Add(newRoom);
        
        // Zwraca status 201 Created z adresem nowej sali
        return CreatedAtAction(nameof(GetRoom), new { id = newRoom.Id }, newRoom);
    }

    // PUT /api/rooms/{id}
    [HttpPut("{id}")]
    public IActionResult UpdateRoom(int id, [FromBody] Room updatedRoom)
    {
        var room = DataStore.Rooms.FirstOrDefault(r => r.Id == id);
        if (room == null) return NotFound();

        room.Name = updatedRoom.Name;
        room.BuildingCode = updatedRoom.BuildingCode;
        room.Floor = updatedRoom.Floor;
        room.Capacity = updatedRoom.Capacity;
        room.HasProjector = updatedRoom.HasProjector;
        room.IsActive = updatedRoom.IsActive;

        return Ok(room);
    }

    // DELETE /api/rooms/{id}
    [HttpDelete("{id}")]
    public IActionResult DeleteRoom(int id)
    {
        var room = DataStore.Rooms.FirstOrDefault(r => r.Id == id);
        if (room == null) return NotFound();

        // Reguła biznesowa: blokada usunięcia, gdy są przyszłe rezerwacje
        bool hasFutureReservations = DataStore.Reservations.Any(r => r.RoomId == id && r.Date >= DateTime.Today);
        if (hasFutureReservations)
            return Conflict("Nie można usunąć sali, która ma przypisane przyszłe rezerwacje.");

        DataStore.Rooms.Remove(room);
        return NoContent(); // Zwraca 204 No Content
    }
}