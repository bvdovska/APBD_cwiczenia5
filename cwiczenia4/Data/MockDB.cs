using cwiczenia4.Models;

namespace cwiczenia4.Data;

public static class MockDb
{
    public static List<Room> Rooms { get; set; } = new List<Room>()
    {
        new Room { Id = 1, Name = "Lab 101", BuildingCode = "A", Floor = 1, Capacity = 20, HasProjector = true, IsActive = true },
        new Room { Id = 2, Name = "Lab 204", BuildingCode = "B", Floor = 2, Capacity = 24, HasProjector = true, IsActive = true },
        new Room { Id = 3, Name = "Small Room", BuildingCode = "A", Floor = 1, Capacity = 5, HasProjector = false, IsActive = true },
        new Room { Id = 4, Name = "Auditorium", BuildingCode = "C", Floor = 0, Capacity = 100, HasProjector = true, IsActive = true },
        new Room { Id = 5, Name = "Old Storage", BuildingCode = "B", Floor = -1, Capacity = 10, HasProjector = false, IsActive = false }
    };

    public static List<Reservation> Reservations { get; set; } = new List<Reservation>()
    {
        new Reservation { Id = 1, RoomId = 1, OrganizerName = "Jan Kowalski", Topic = "C# Basics", Date = new DateOnly(2026, 5, 10), StartTime = new TimeSpan(10, 0, 0), EndTime = new TimeSpan(12, 0, 0), Status = "confirmed" },
        new Reservation { Id = 2, RoomId = 2, OrganizerName = "Anna Nowak", Topic = "Web API", Date = new DateOnly(2026, 5, 10), StartTime = new TimeSpan(14, 0, 0), EndTime = new TimeSpan(16, 0, 0), Status = "confirmed" }
    };
}