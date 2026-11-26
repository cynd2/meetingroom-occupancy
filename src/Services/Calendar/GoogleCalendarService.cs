using Google.Apis.Calendar.v3;
using Google.Apis.Calendar.v3.Data;
using MeetingRoomSystem.Interfaces;
using MeetingRoomSystem.Models;

namespace MeetingRoomSystem.Services.Calendar;

public class GoogleCalendarService : ICalendarService
{
    private static readonly TimeSpan LookAhead = TimeSpan.FromHours(8);

    private readonly IGoogleCalendarClientProvider _clientProvider;
    private readonly ILogger<GoogleCalendarService> _logger;

    public GoogleCalendarService(
        IGoogleCalendarClientProvider clientProvider, ILogger<GoogleCalendarService> logger)
    {
        _clientProvider = clientProvider;
        _logger         = logger;
    }

    public async Task<List<Booking>> GetActiveBookingsAsync(string calendarId, CancellationToken ct = default)
    {
        // Outside the try block: an authorization failure must reach the caller.
        var client = await _clientProvider.GetClientAsync(ct);

        try
        {
            var now = DateTimeOffset.UtcNow;
            var request = client.Events.List(calendarId);
            request.TimeMinDateTimeOffset = now;
            request.TimeMaxDateTimeOffset = now + LookAhead;
            request.SingleEvents          = true;
            request.ShowDeleted           = false;
            request.OrderBy               = EventsResource.ListRequest.OrderByEnum.StartTime;

            var response = await request.ExecuteAsync(ct);

            return (response.Items ?? new List<Event>())
                .Select(e => MapToBooking(e, calendarId))
                .Where(b => !b.IsCancelled())
                .ToList();
        }
        catch (Exception ex) when (!ct.IsCancellationRequested)
        {
            // Known limitation: callers cannot tell this apart from "no bookings".
            _logger.LogError(ex, "Error fetching bookings for room {RoomId}", calendarId);
            return [];
        }
    }

    private static Booking MapToBooking(Event googleEvent, string calendarId) => new()
    {
        EventId        = googleEvent.Id ?? string.Empty,
        RoomId         = calendarId,
        Title          = googleEvent.Summary ?? "(No title)",
        StartTime      = ToUtc(googleEvent.Start),
        EndTime        = ToUtc(googleEvent.End),
        OrganizerEmail = googleEvent.Organizer?.Email       ?? "unknown",
        OrganizerName  = googleEvent.Organizer?.DisplayName ?? "unknown",
        Status         = googleEvent.Status ?? BookingStatuses.Confirmed,
    };

    // All-day events carry only a date.
    private static DateTime ToUtc(EventDateTime time)
        => time.DateTimeDateTimeOffset?.UtcDateTime ?? ParseAllDayDate(time.Date);

    private static DateTime ParseAllDayDate(string? date)
        => DateTime.TryParse(date, out var parsed)
            ? DateTime.SpecifyKind(parsed, DateTimeKind.Utc)
            : DateTime.MinValue;
}
