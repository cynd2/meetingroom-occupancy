using MeetingRoomSystem.Models;

namespace MeetingRoomSystem.Data.Repositories;

public interface IRoomRepository
{
    /// <summary>All rooms with their current booking, in insertion order.</summary>
    Task<List<MeetingRoom>> GetAllAsync(CancellationToken ct = default);
    Task<MeetingRoom?> FindAsync(int id, CancellationToken ct = default);

    Task<List<string>> GetCameraRoomIdsAsync(CancellationToken ct = default);
    Task<List<string>> GetCalendarRoomIdsAsync(CancellationToken ct = default);

    Task UpdateOccupancyAsync(string cameraRoomId, bool isOccupied, DateTime checkedAt, CancellationToken ct = default);
    Task UpdateCurrentBookingAsync(string calendarRoomId, string? eventId, CancellationToken ct = default);
}
