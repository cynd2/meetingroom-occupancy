namespace MeetingRoomSystem.Services.Dashboard;

/// <summary>Times are stored in UTC and displayed in office time (WIB, UTC+7).</summary>
public static class OfficeTime
{
    private static readonly TimeSpan Offset = TimeSpan.FromHours(7);

    /// <summary>Booking time, e.g. "14:05".</summary>
    public static string ToClock(DateTime utc) => utc.Add(Offset).ToString("HH:mm");

    /// <summary>Activity chart label, e.g. "14.05".</summary>
    public static string ToChartLabel(DateTime utc) => utc.Add(Offset).ToString("HH.mm");
}
