using MeetingRoomSystem.Models;

namespace MeetingRoomSystem.Interfaces;

public interface IPersonDetector
{
    /// <summary>People found in the image with at least the configured confidence.</summary>
    Task<IReadOnlyList<PersonDetection>> DetectAsync(byte[] imageBytes, CancellationToken ct = default);
}
