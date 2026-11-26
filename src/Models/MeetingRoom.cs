namespace MeetingRoomSystem.Models;

public class MeetingRoom
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public string ResourceEmail { get; set; } = string.Empty;

    // Camera state, written after each detection cycle.
    // CameraRoomId is the camera snapshot URL; null means no camera is assigned.
    public string? CameraRoomId { get; set; }
    public bool IsOccupied { get; set; }
    public DateTime? LastCheckedAt { get; set; }

    // Calendar state, written after each calendar sync.
    // CalendarRoomId is the Google Calendar ID; null means no calendar is assigned.
    public string? CalendarRoomId { get; set; }
    public string? CurrentBookingEventId { get; set; }    // FK → Booking.EventId
    public Booking? CurrentBooking { get; set; }          // EF Core navigation property

    public bool IsBookedAt(DateTime utcNow)
        => CurrentBooking?.IsActiveAt(utcNow) == true;

    /// <summary>Compares the booking with the latest occupancy reading.</summary>
    public RoomStatus GetStatus(DateTime utcNow) => (IsBookedAt(utcNow), IsOccupied) switch
    {
        (true,  false) => RoomStatus.Ghost,
        (false, true)  => RoomStatus.Squatter,
        (true,  true)  => RoomStatus.Occupied,
        (false, false) => RoomStatus.Free,
    };

    /// <summary>
    /// Like <see cref="GetStatus"/>, but relies on the calendar alone
    /// for rooms that have never been checked by a camera.
    /// </summary>
    public RoomStatus GetDashboardStatus(DateTime utcNow)
    {
        if (LastCheckedAt.HasValue) return GetStatus(utcNow);

        return IsBookedAt(utcNow) ? RoomStatus.Occupied : RoomStatus.Free;
    }
}
