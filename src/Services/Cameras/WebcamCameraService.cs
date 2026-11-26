using Microsoft.Extensions.Options;
using OpenCvSharp;
using MeetingRoomSystem.Interfaces;

namespace MeetingRoomSystem.Services.Cameras;

/// <summary>Captures a frame from a local webcam and returns JPEG bytes.</summary>
public class WebcamCameraService : ICameraService
{
    // Discarded frames that let the camera adjust its exposure.
    private const int WarmupFrames = 5;

    private readonly int _deviceIndex;
    private readonly ILogger<WebcamCameraService> _logger;

    public WebcamCameraService(IOptions<CameraOptions> options, ILogger<WebcamCameraService> logger)
    {
        _deviceIndex = options.Value.WebcamDeviceIndex;
        _logger      = logger;
    }

    public Task<byte[]> CaptureFrameBytesAsync(string cameraRoomId, CancellationToken ct = default)
        => Task.Run(() => Capture(cameraRoomId), ct);

    private byte[] Capture(string cameraRoomId)
    {
        using var capture = new VideoCapture(_deviceIndex);

        if (!capture.IsOpened())
            throw new InvalidOperationException(
                $"Could not open webcam at device index {_deviceIndex}.");

        using var frame = new Mat();
        for (int i = 0; i < WarmupFrames; i++)
            capture.Read(frame);

        if (!capture.Read(frame) || frame.Empty())
            throw new InvalidOperationException("Webcam returned an empty frame.");

        Cv2.ImEncode(".jpg", frame, out var bytes);

        _logger.LogDebug("Webcam frame encoded for room {RoomId}: {Bytes} bytes",
            cameraRoomId, bytes.Length);

        return bytes;
    }
}
