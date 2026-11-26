using MeetingRoomSystem.Models;

namespace MeetingRoomSystem.Services.Detection;

/// <summary>
/// Confirms ghost bookings and squatters only after several consecutive readings agree.
/// Not wired into the application yet: nothing registers or calls it.
/// </summary>
public class GhostBookingDetector
{
    private readonly int _consecutiveThreshold;
    private readonly ILogger<GhostBookingDetector> _logger;

    public GhostBookingDetector(
        ILogger<GhostBookingDetector> logger,
        int consecutiveThreshold = 10)
    {
        _logger               = logger;
        _consecutiveThreshold = consecutiveThreshold;
    }

    public GhostBooking? CheckForGhost(
        string roomId, Booking activeBooking, IEnumerable<RoomSnapshot> recentSnapshots)
    {
        var emptyMinutes = MinutesConfirmed(roomId, recentSnapshots, personPresent: false);
        if (emptyMinutes is null) return null;

        _logger.LogWarning(
            "Ghost confirmed — {Room}, booked by {Email}, empty ~{Min} min",
            roomId, activeBooking.OrganizerEmail, emptyMinutes);

        return new GhostBooking
        {
            EventId          = activeBooking.EventId,
            RoomName         = roomId,
            OrganizerEmail   = activeBooking.OrganizerEmail,
            BookingStartTime = activeBooking.StartTime,
            BookingEndTime   = activeBooking.EndTime,
            DetectedAt       = DateTime.UtcNow,
            EmptyForMinutes  = emptyMinutes.Value
        };
    }

    public Squatter? CheckForSquatter(string roomId, IEnumerable<RoomSnapshot> recentSnapshots)
    {
        var occupiedMinutes = MinutesConfirmed(roomId, recentSnapshots, personPresent: true);
        if (occupiedMinutes is null) return null;

        _logger.LogInformation(
            "Squatter detected — {Room}, no booking, occupied ~{Min} min (record only, no alert sent)",
            roomId, occupiedMinutes);

        return new Squatter
        {
            RoomName           = roomId,
            DetectedAt         = DateTime.UtcNow,
            OccupiedForMinutes = occupiedMinutes.Value
        };
    }

    // Null unless the latest N reliable snapshots all agree; otherwise the minutes they span.
    private int? MinutesConfirmed(
        string roomId, IEnumerable<RoomSnapshot> snapshots, bool personPresent)
    {
        var latest = snapshots
            .Where(s => s.CameraAvailable)
            .OrderByDescending(s => s.CapturedAt)
            .Take(_consecutiveThreshold)
            .ToList();

        if (latest.Count < _consecutiveThreshold)
        {
            _logger.LogDebug("{Room}: {Count}/{Threshold} reliable snapshots — not enough data yet",
                roomId, latest.Count, _consecutiveThreshold);
            return null;
        }

        if (latest.Any(s => s.PersonDetected != personPresent)) return null;

        return (int)(DateTime.UtcNow - latest[^1].CapturedAt).TotalMinutes;
    }
}
