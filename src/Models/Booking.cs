namespace MeetingRoomSystem.Models;

public class Booking
{
    public int Id { get; set; }

    /// <summary>Google Calendar's unique ID for this event (primary key).</summary>
    public string EventId { get; set; } = string.Empty;
    public string RoomId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;

    public string OrganizerEmail { get; set; } = string.Empty;
    public string OrganizerName { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime LastSyncedAt { get; set; } = DateTime.UtcNow;

    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public string Status { get; set; } = string.Empty;

    public bool IsActiveAt(DateTime utcNow)
        => Status == BookingStatuses.Confirmed
           && utcNow >= StartTime
           && utcNow <= EndTime;

    public bool IsCancelled() => Status == BookingStatuses.Cancelled;
}

/// <summary>Event status values as returned by Google Calendar.</summary>
public static class BookingStatuses
{
    public const string Confirmed = "confirmed";
    public const string Cancelled = "cancelled";
}
