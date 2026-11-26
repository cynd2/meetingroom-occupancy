using MeetingRoomSystem.Data.Repositories;
using MeetingRoomSystem.Interfaces;

namespace MeetingRoomSystem.Services.Calendar;

public interface ICalendarSyncService
{
    /// <summary>Stores a room's bookings and marks the one currently in progress.</summary>
    Task SyncRoomAsync(string calendarId, CancellationToken ct = default);
}

public class CalendarSyncService : ICalendarSyncService
{
    private readonly ICalendarService _calendar;
    private readonly IBookingRepository _bookings;
    private readonly IRoomRepository _rooms;
    private readonly TimeProvider _clock;
    private readonly ILogger<CalendarSyncService> _logger;

    public CalendarSyncService(
        ICalendarService calendar,
        IBookingRepository bookings,
        IRoomRepository rooms,
        TimeProvider clock,
        ILogger<CalendarSyncService> logger)
    {
        _calendar = calendar;
        _bookings = bookings;
        _rooms    = rooms;
        _clock    = clock;
        _logger   = logger;
    }

    public async Task SyncRoomAsync(string calendarId, CancellationToken ct = default)
    {
        var bookings = await _calendar.GetActiveBookingsAsync(calendarId, ct);

        _logger.LogInformation(
            "Room {RoomId}: {Count} booking(s) from calendar", calendarId, bookings.Count);

        foreach (var booking in bookings)
            await _bookings.UpsertAsync(booking, ct);

        var now = _clock.GetUtcNow().UtcDateTime;
        var current = bookings.FirstOrDefault(b => b.IsActiveAt(now));
        await _rooms.UpdateCurrentBookingAsync(calendarId, current?.EventId, ct);
    }
}
