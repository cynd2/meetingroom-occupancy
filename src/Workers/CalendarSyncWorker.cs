using MeetingRoomSystem.Data.Repositories;
using MeetingRoomSystem.Services.Calendar;

namespace MeetingRoomSystem.Workers;

/// <summary>Syncs every room that has a Google Calendar.</summary>
public class CalendarSyncWorker : PeriodicRoomWorker
{
    public CalendarSyncWorker(IServiceScopeFactory scopeFactory, ILogger<CalendarSyncWorker> logger)
        : base(scopeFactory, TimeSpan.FromMinutes(10), logger) { }

    protected override Task<List<string>> GetRoomIdsAsync(IServiceProvider services, CancellationToken ct)
        => services.GetRequiredService<IRoomRepository>().GetCalendarRoomIdsAsync(ct);

    protected override Task ProcessRoomAsync(IServiceProvider services, string roomId, CancellationToken ct)
        => services.GetRequiredService<ICalendarSyncService>().SyncRoomAsync(roomId, ct);
}
