using MeetingRoomSystem.Interfaces;

namespace MeetingRoomSystem.Services.Cameras;

/// <summary>Fetches a JPEG snapshot from the camera's HTTP/HTTPS URL.</summary>
public class HttpSnapshotCameraService : ICameraService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<HttpSnapshotCameraService> _logger;

    public HttpSnapshotCameraService(HttpClient httpClient, ILogger<HttpSnapshotCameraService> logger)
    {
        _httpClient = httpClient;
        _logger     = logger;
    }

    public async Task<byte[]> CaptureFrameBytesAsync(string cameraRoomId, CancellationToken ct = default)
    {
        var bytes = await _httpClient.GetByteArrayAsync(cameraRoomId, ct);

        _logger.LogDebug("Snapshot received: {Bytes} bytes", bytes.Length);
        return bytes;
    }
}
