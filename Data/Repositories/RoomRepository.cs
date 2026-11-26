using Microsoft.EntityFrameworkCore;
using MeetingRoomSystem.Models;

namespace MeetingRoomSystem.Data.Repositories;

public class RoomRepository : IRoomRepository
{
    private readonly AppDbContext _db;

    public RoomRepository(AppDbContext db) => _db = db;

    public Task<List<MeetingRoom>> GetAllAsync(CancellationToken ct = default)
        => _db.MeetingRooms
            .AsNoTracking()
            .Include(r => r.CurrentBooking)
            .OrderBy(r => r.Id)
            .ToListAsync(ct);

    public Task<MeetingRoom?> FindAsync(int id, CancellationToken ct = default)
        => _db.MeetingRooms
            .AsNoTracking()
            .Include(r => r.CurrentBooking)
            .FirstOrDefaultAsync(r => r.Id == id, ct);

    public Task<List<string>> GetCameraRoomIdsAsync(CancellationToken ct = default)
        => _db.MeetingRooms
            .Where(r => r.CameraRoomId != null && r.CameraRoomId != "")
            .OrderBy(r => r.Id)
            .Select(r => r.CameraRoomId!)
            .ToListAsync(ct);

    public Task<List<string>> GetCalendarRoomIdsAsync(CancellationToken ct = default)
        => _db.MeetingRooms
            .Where(r => r.CalendarRoomId != null && r.CalendarRoomId != "")
            .Select(r => r.CalendarRoomId!)
            .Distinct()
            .ToListAsync(ct);

    public async Task UpdateOccupancyAsync(
        string cameraRoomId, bool isOccupied, DateTime checkedAt, CancellationToken ct = default)
    {
        var room = await _db.MeetingRooms
            .FirstOrDefaultAsync(r => r.CameraRoomId == cameraRoomId, ct);
        if (room is null) return;

        room.IsOccupied    = isOccupied;
        room.LastCheckedAt = checkedAt;
        await _db.SaveChangesAsync(ct);
    }

    public async Task UpdateCurrentBookingAsync(
        string calendarRoomId, string? eventId, CancellationToken ct = default)
    {
        var room = await _db.MeetingRooms
            .FirstOrDefaultAsync(r => r.CalendarRoomId == calendarRoomId, ct);
        if (room is null) return;

        room.CurrentBookingEventId = eventId;
        await _db.SaveChangesAsync(ct);
    }
}
