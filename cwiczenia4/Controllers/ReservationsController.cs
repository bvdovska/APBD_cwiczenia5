using cwiczenia4.Models;
using cwiczenia4.DTOs;
using cwiczenia4.Data;
using Microsoft.AspNetCore.Mvc;

namespace cwiczenia4.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ReservationsController : ControllerBase
{
    [HttpGet]
    public ActionResult<IEnumerable<Reservation>> Get([FromQuery] DateOnly? date, [FromQuery] string? status, [FromQuery] int? roomId)
    {
        var query = MockDb.Reservations.AsQueryable();
        if (date.HasValue) query = query.Where(r => r.Date == date);
        if (!string.IsNullOrEmpty(status)) query = query.Where(r => r.Status == status);
        if (roomId.HasValue) query = query.Where(r => r.RoomId == roomId);
        
        return Ok(query.ToList());
    }

    [HttpGet("{id}")]
    public ActionResult<Reservation> GetById(int id)
    {
        var res = MockDb.Reservations.FirstOrDefault(r => r.Id == id);
        return res == null ? NotFound() : Ok(res);
    }

    [HttpPost]
    public IActionResult Post([FromBody] CreateReservationDto dto)
    {
        var room = MockDb.Rooms.FirstOrDefault(r => r.Id == dto.RoomId);
        if (room == null) return NotFound("Room not found.");
        if (!room.IsActive) return BadRequest("Room is inactive.");

        bool overlap = MockDb.Reservations.Any(r => 
            r.RoomId == dto.RoomId && 
            r.Date == dto.Date && 
            r.StartTime < dto.EndTime && r.EndTime > dto.StartTime);

        if (overlap) return Conflict("Room is already booked at this time.");

        var res = new Reservation
        {
            Id = MockDb.Reservations.Any() ? MockDb.Reservations.Max(r => r.Id) + 1 : 1,
            RoomId = dto.RoomId,
            OrganizerName = dto.OrganizerName,
            Topic = dto.Topic,
            Date = dto.Date,
            StartTime = dto.StartTime,
            EndTime = dto.EndTime,
            Status = dto.Status
        };
        MockDb.Reservations.Add(res);
        return CreatedAtAction(nameof(GetById), new { id = res.Id }, res);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var res = MockDb.Reservations.FirstOrDefault(r => r.Id == id);
        if (res == null) return NotFound();
        MockDb.Reservations.Remove(res);
        return NoContent();
    }
}