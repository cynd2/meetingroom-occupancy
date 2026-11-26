namespace MeetingRoomSystem.Interfaces;

public interface ICameraService
{
    /// <summary>Captures one frame as encoded image bytes. Throws if the camera is unavailable.</summary>
    Task<byte[]> CaptureFrameBytesAsync(string cameraRoomId, CancellationToken ct = default);
}
