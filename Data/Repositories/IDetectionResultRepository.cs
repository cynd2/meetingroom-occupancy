using MeetingRoomSystem.Models;

namespace MeetingRoomSystem.Data.Repositories;

public interface IDetectionResultRepository
{
    Task<DetectionResult?> GetLatestAsync(string cameraRoomId, CancellationToken ct = default);
}
