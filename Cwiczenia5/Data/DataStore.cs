using Cwiczenia5.Models;

namespace Cwiczenia5.Data;

public static class DataStore
{
    public static List<Room> Rooms { get; set; } = new()
    {
        new Room { Id = 1, Name = "Lab 101", BuildingCode = "A", Floor = 1, Capacity = 30, HasProjector = true, IsActive = true },
        new Room { Id = 2, Name = "Aula A", BuildingCode = "A", Floor = 0, Capacity = 200, HasProjector = true, IsActive = true },
        new Room { Id = 3, Name = "Sala 204", BuildingCode = "B", Floor = 2, Capacity = 15, HasProjector = false, IsActive = true },
        new Room { Id = 4, Name = "Piwnica", BuildingCode = "C", Floor = -1, Capacity = 10, HasProjector = false, IsActive = false }
    };

    public static List<Reservation> Reservations { get; set; } = new()
    {
        new Reservation { Id = 1, RoomId = 1, OrganizerName = "Jan Kowalski", Topic = "Bazy Danych", Date = DateTime.Parse("2026-05-10"), StartTime = TimeSpan.Parse("08:00"), EndTime = TimeSpan.Parse("10:00"), Status = "confirmed" },
        new Reservation { Id = 2, RoomId = 2, OrganizerName = "Anna Nowak", Topic = "Wykład C#", Date = DateTime.Parse("2026-05-10"), StartTime = TimeSpan.Parse("10:15"), EndTime = TimeSpan.Parse("12:00"), Status = "planned" },
        new Reservation { Id = 3, RoomId = 3, OrganizerName = "Marek Kot", Topic = "Konsultacje", Date = DateTime.Parse("2026-05-11"), StartTime = TimeSpan.Parse("14:00"), EndTime = TimeSpan.Parse("15:00"), Status = "planned" }
    };
}