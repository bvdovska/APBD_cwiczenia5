using cwiczenia4.Models;
using cwiczenia4.DTOs;
using cwiczenia4.Data;
using Microsoft.AspNetCore.Mvc;

namespace cwiczenia4.Controllers;

[Route("api/[controller]")]
[ApiController]
public class RoomsController : ControllerBase
{
    [HttpGet]
    public ActionResult<IEnumerable<Room>> Get([FromQuery] int? minCapacity, [FromQuery] bool? hasProjector, [FromQuery] bool? activeOnly)
    {
        var query = MockDb.Rooms.AsQueryable();
        if (minCapacity.HasValue) query = query.Where(r => r.Capacity >= minCapacity);
        if (hasProjector.HasValue) query = query.Where(r => r.HasProjector == hasProjector);
        if (activeOnly == true) query = query.Where(r => r.IsActive);
        
        return Ok(query.ToList());
    }

    [HttpGet("{id}")]
    public ActionResult<Room> GetById(int id)
    {
        var room = MockDb.Rooms.FirstOrDefault(r => r.Id == id);
        return room == null ? NotFound() : Ok(room);
    }

    [HttpGet("building/{buildingCode}")]
    public ActionResult<IEnumerable<Room>> GetByBuilding(string buildingCode)
    {
        var rooms = MockDb.Rooms.Where(r => r.BuildingCode.Equals(buildingCode, StringComparison.OrdinalIgnoreCase)).ToList();
        return Ok(rooms);
    }

    [HttpPost]
    public IActionResult Post([FromBody] CreateRoomDto dto)
    {
        var room = new Room
        {
            Id = MockDb.Rooms.Any() ? MockDb.Rooms.Max(r => r.Id) + 1 : 1,
            Name = dto.Name,
            BuildingCode = dto.BuildingCode,
            Floor = dto.Floor,
            Capacity = dto.Capacity,
            HasProjector = dto.HasProjector,
            IsActive = dto.IsActive
        };
        MockDb.Rooms.Add(room);
        return CreatedAtAction(nameof(GetById), new { id = room.Id }, room);
    }

    [HttpPut("{id}")]
    public IActionResult Put(int id, [FromBody] CreateRoomDto dto)
    {
        var room = MockDb.Rooms.FirstOrDefault(r => r.Id == id);
        if (room == null) return NotFound();

        room.Name = dto.Name;
        room.BuildingCode = dto.BuildingCode;
        room.Floor = dto.Floor;
        room.Capacity = dto.Capacity;
        room.HasProjector = dto.HasProjector;
        room.IsActive = dto.IsActive;

        return Ok(room);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var room = MockDb.Rooms.FirstOrDefault(r => r.Id == id);
        if (room == null) return NotFound();

        if (MockDb.Reservations.Any(res => res.RoomId == id))
            return Conflict("Cannot delete room with existing reservations.");

        MockDb.Rooms.Remove(room);
        return NoContent();
    }
}