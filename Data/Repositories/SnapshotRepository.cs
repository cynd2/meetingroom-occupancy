using Microsoft.EntityFrameworkCore;
using MeetingRoomSystem.Models;

namespace MeetingRoomSystem.Data.Repositories;

public class SnapshotRepository : ISnapshotRepository
{
    private readonly AppDbContext _db;
    private readonly ILogger<SnapshotRepository> _logger;

    public SnapshotRepository(AppDbContext db, ILogger<SnapshotRepository> logger)
    {
        _db     = db;
        _logger = logger;
    }

    public async Task AddAsync(RoomSnapshot snapshot, CancellationToken ct = default)
    {
        _db.CameraDetections.Add(snapshot);
        await _db.SaveChangesAsync(ct);

        _logger.LogDebug(
            "Saved snapshot for {RoomId}: PersonDetected={Detected}, CameraAvailable={Available}",
            snapshot.RoomId, snapshot.PersonDetected, snapshot.CameraAvailable);
    }

    public async Task<ILookup<string, RoomSnapshot>> GetSinceAsync(
        IReadOnlyCollection<string> cameraRoomIds, DateTime since, CancellationToken ct = default)
    {
        var snapshots = await _db.CameraDetections
            .AsNoTracking()
            .Where(s => cameraRoomIds.Contains(s.RoomId) && s.CapturedAt >= since)
            .OrderBy(s => s.CapturedAt)
            .ToListAsync(ct);

        return snapshots.ToLookup(s => s.RoomId);
    }

    public Task<List<RoomSnapshot>> GetRecentAsync(
        string cameraRoomId, int count, CancellationToken ct = default)
        => _db.CameraDetections
            .AsNoTracking()
            .Where(s => s.RoomId == cameraRoomId)
            .OrderByDescending(s => s.CapturedAt)
            .Take(count)
            .OrderBy(s => s.CapturedAt)
            .ToListAsync(ct);
}
