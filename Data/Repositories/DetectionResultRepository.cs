using Microsoft.EntityFrameworkCore;
using MeetingRoomSystem.Models;

namespace MeetingRoomSystem.Data.Repositories;

public class DetectionResultRepository : IDetectionResultRepository
{
    private readonly AppDbContext _db;

    public DetectionResultRepository(AppDbContext db) => _db = db;

    public Task<DetectionResult?> GetLatestAsync(string cameraRoomId, CancellationToken ct = default)
        => _db.DetectionResults
            .AsNoTracking()
            .Where(d => d.RoomId == cameraRoomId)
            .OrderByDescending(d => d.EvaluatedAt)
            .FirstOrDefaultAsync(ct);
}
