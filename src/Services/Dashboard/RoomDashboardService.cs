using MeetingRoomSystem.Contracts;
using MeetingRoomSystem.Data.Repositories;
using MeetingRoomSystem.Models;

namespace MeetingRoomSystem.Services.Dashboard;

public class RoomDashboardService : IRoomDashboardService
{
    // How far back snapshots are read to measure how long an anomaly has lasted.
    private static readonly TimeSpan AnomalyWindow = TimeSpan.FromMinutes(60);
    private static readonly TimeSpan ChartWindow = TimeSpan.FromMinutes(15);
    private const int DetailSnapshotCount = 15;
    private const int DiagnosticsCameraIdLength = 30;

    private readonly IRoomRepository _rooms;
    private readonly IBookingRepository _bookings;
    private readonly ISnapshotRepository _snapshots;
    private readonly IDetectionResultRepository _results;
    private readonly TimeProvider _clock;

    public RoomDashboardService(
        IRoomRepository rooms,
        IBookingRepository bookings,
        ISnapshotRepository snapshots,
        IDetectionResultRepository results,
        TimeProvider clock)
    {
        _rooms     = rooms;
        _bookings  = bookings;
        _snapshots = snapshots;
        _results   = results;
        _clock     = clock;
    }

    private DateTime UtcNow => _clock.GetUtcNow().UtcDateTime;

    public async Task<DashboardResponse> GetDashboardAsync(CancellationToken ct = default)
    {
        var now = UtcNow;
        var rooms = await _rooms.GetAllAsync(ct);

        var calendarIds = rooms.Select(r => r.CalendarRoomId).OfType<string>().Where(id => id != "").ToList();
        var nextBookings = await _bookings.GetNextByRoomAsync(calendarIds, now, ct);
        var snapshots = await GetRecentSnapshotsAsync(rooms, now, ct);

        var cards = rooms
            .OrderBy(r => r.Location, StringComparer.Ordinal)
            .ThenBy(r => r.Name, StringComparer.Ordinal)
            .Select(room => BuildCard(
                room,
                SnapshotsFor(room, snapshots),
                nextBookings.GetValueOrDefault(room.CalendarRoomId ?? ""),
                now))
            .ToList();

        var floors = cards
            .GroupBy(c => c.Floor)
            .Select(g => new FloorResponse(
                g.Key,
                g.OrderBy(c => DisplayOrder(c.Status)).ThenBy(c => c.Name).ToList()))
            .ToList();

        // Ghost and squatter rooms count as occupied.
        var free = cards.Count(c => c.Status == ToApiStatus(RoomStatus.Free));
        var summary = new DashboardSummary(cards.Count, free, cards.Count - free);

        return new DashboardResponse(summary, floors);
    }

    public async Task<RoomDetailResponse?> GetRoomAsync(int id, CancellationToken ct = default)
    {
        var room = await _rooms.FindAsync(id, ct);
        if (room is null) return null;

        DetectionResult? verdict = null;
        List<RoomSnapshot> recent = [];

        if (!string.IsNullOrEmpty(room.CameraRoomId))
        {
            verdict = await _results.GetLatestAsync(room.CameraRoomId, ct);
            recent  = await _snapshots.GetRecentAsync(room.CameraRoomId, DetailSnapshotCount, ct);
        }

        return new RoomDetailResponse(
            new RoomInfoResponse(
                room.Id, room.Name, room.Location, room.Capacity, room.ResourceEmail,
                ToApiStatus(room.GetStatus(UtcNow))),
            verdict is null
                ? null
                : new VerdictResponse(verdict.Status, verdict.EvaluatedAt, verdict.AnomalyMinutes),
            ActivityTimeline.BuildPoints(recent));
    }

    public async Task<IReadOnlyList<RoomDiagnosticsResponse>> GetDiagnosticsAsync(CancellationToken ct = default)
    {
        var now = UtcNow;
        var rooms = await _rooms.GetAllAsync(ct);
        var snapshots = await GetRecentSnapshotsAsync(rooms, now, ct);

        return rooms.Select(room =>
        {
            var roomSnapshots = SnapshotsFor(room, snapshots);
            var status = room.GetDashboardStatus(now);
            var last = roomSnapshots.LastOrDefault();

            return new RoomDiagnosticsResponse(
                room.Name,
                status.ToString(),
                room.IsOccupied,
                room.IsBookedAt(now),
                room.CurrentBookingEventId,
                room.CurrentBooking?.IsActiveAt(now),
                room.CurrentBooking?.EndTime.ToString("HH:mm:ss") + " UTC",
                roomSnapshots.Count,
                AnomalyCalculator.GetAnomalyMinutes(status, roomSnapshots, now),
                last?.PersonDetected,
                last?.CameraAvailable,
                last?.CapturedAt.ToString("HH:mm:ss") + " UTC",
                Tail(room.CameraRoomId, DiagnosticsCameraIdLength));
        }).ToList();
    }

    private Task<ILookup<string, RoomSnapshot>> GetRecentSnapshotsAsync(
        IEnumerable<MeetingRoom> rooms, DateTime now, CancellationToken ct)
    {
        var cameraIds = rooms.Select(r => r.CameraRoomId).OfType<string>().Where(id => id != "").ToList();
        return _snapshots.GetSinceAsync(cameraIds, now - AnomalyWindow, ct);
    }

    private static RoomCardResponse BuildCard(
        MeetingRoom room, IReadOnlyList<RoomSnapshot> snapshots, Booking? next, DateTime now)
    {
        var status = room.GetDashboardStatus(now);
        var anomalyMinutes = AnomalyCalculator.GetAnomalyMinutes(status, snapshots, now);
        var chartSnapshots = snapshots.Where(s => s.CapturedAt >= now - ChartWindow).ToList();

        return new RoomCardResponse(
            Id:              room.Id,
            Name:            room.Name,
            Floor:           room.Location,
            Seats:           room.Capacity,
            Email:           room.ResourceEmail,
            Status:          ToApiStatus(status),
            LastChecked:     DescribeAge(room.LastCheckedAt, now),
            CurrentBooking:  ToCurrentBooking(room.CurrentBooking, now),
            NextBooking:     ToNextBooking(next, now),
            EmptyForMins:    status == RoomStatus.Ghost    ? anomalyMinutes : null,
            OccupiedForMins: status == RoomStatus.Squatter ? anomalyMinutes : null,
            Activity:        ActivityTimeline.BuildPoints(chartSnapshots),
            TimeLabels:      ActivityTimeline.BuildLabels(chartSnapshots),
            CalendarId:      room.CalendarRoomId);
    }

    private static List<RoomSnapshot> SnapshotsFor(
        MeetingRoom room, ILookup<string, RoomSnapshot> snapshots)
        => snapshots[room.CameraRoomId ?? ""].ToList();

    private static CurrentBookingResponse? ToCurrentBooking(Booking? booking, DateTime now)
        => booking is null
            ? null
            : new CurrentBookingResponse(
                string.IsNullOrEmpty(booking.OrganizerName) ? booking.OrganizerEmail : booking.OrganizerName,
                OfficeTime.ToClock(booking.StartTime),
                OfficeTime.ToClock(booking.EndTime),
                MinutesUntil(booking.EndTime, now));

    private static NextBookingResponse? ToNextBooking(Booking? booking, DateTime now)
    {
        if (booking is null) return null;

        var start = OfficeTime.ToClock(booking.StartTime);
        var end = OfficeTime.ToClock(booking.EndTime);

        return new NextBookingResponse($"{start} – {end}", start, MinutesUntil(booking.StartTime, now));
    }

    private static int MinutesUntil(DateTime time, DateTime now)
        => Math.Max(0, (int)(time - now).TotalMinutes);

    private static string? DescribeAge(DateTime? checkedAt, DateTime now)
    {
        if (checkedAt is null) return null;

        var minutes = (int)(now - checkedAt.Value).TotalMinutes;
        return minutes <= 1 ? "just now" : $"{minutes} min ago";
    }

    private static string ToApiStatus(RoomStatus status) => status.ToString().ToLowerInvariant();

    // Available rooms first.
    private static int DisplayOrder(string apiStatus) => apiStatus switch
    {
        "free"     => 0,
        "ghost"    => 1,
        "occupied" => 2,
        "squatter" => 3,
        _          => 4,
    };

    private static string? Tail(string? value, int length)
        => value is null || value.Length <= length ? value : value[^length..];
}
