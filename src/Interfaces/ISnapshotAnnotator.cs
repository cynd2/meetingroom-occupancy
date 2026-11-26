using MeetingRoomSystem.Models;

namespace MeetingRoomSystem.Interfaces;

public interface ISnapshotAnnotator
{
    /// <summary>Saves the image with detections drawn on it.</summary>
    /// <returns>The saved file path, or an empty string if nothing was saved.</returns>
    Task<string> SaveAsync(
        byte[] imageBytes,
        IReadOnlyList<PersonDetection> detections,
        string cameraRoomId,
        CancellationToken ct = default);
}
