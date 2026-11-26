using MeetingRoomSystem.Contracts;
using MeetingRoomSystem.Models;

namespace MeetingRoomSystem.Services.Dashboard;

/// <summary>Turns snapshots (oldest first) into activity chart data.</summary>
public static class ActivityTimeline
{
    public static List<ActivityPoint> BuildPoints(IEnumerable<RoomSnapshot> snapshots)
        => snapshots
            .Select(s => new ActivityPoint(OfficeTime.ToChartLabel(s.CapturedAt), s.PersonDetected ? 1 : 0))
            .ToList();

    /// <summary>Four evenly spaced time labels across the activity window.</summary>
    public static string[] BuildLabels(IReadOnlyList<RoomSnapshot> snapshots)
    {
        if (snapshots.Count == 0) return [];

        var first = snapshots[0].CapturedAt;
        if (snapshots.Count == 1) return [OfficeTime.ToChartLabel(first)];

        var last = snapshots[^1].CapturedAt;
        var spanMinutes = (last - first).TotalMinutes;

        return
        [
            OfficeTime.ToChartLabel(first),
            OfficeTime.ToChartLabel(first.AddMinutes(spanMinutes / 3)),
            OfficeTime.ToChartLabel(first.AddMinutes(spanMinutes * 2 / 3)),
            OfficeTime.ToChartLabel(last),
        ];
    }
}
