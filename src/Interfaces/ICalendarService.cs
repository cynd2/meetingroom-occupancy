using MeetingRoomSystem.Models;

namespace MeetingRoomSystem.Interfaces;

public interface ICalendarService
{
    /// <summary>Current and upcoming (next few hours) bookings of a room calendar.</summary>
    Task<List<Booking>> GetActiveBookingsAsync(string calendarId, CancellationToken ct = default);
}
