using Microsoft.Extensions.Options;
using MeetingRoomSystem.Interfaces;

namespace MeetingRoomSystem.Services.Cameras;

/// <summary>
/// Fetches a JPEG snapshot from a UniFi Protect NVR. The room's camera URL follows
/// https://{nvr-host}/proxy/protect/api/cameras/{cameraId}/snapshot
/// </summary>
public class UnifiCameraService : ICameraService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<UnifiCameraService> _logger;

    public UnifiCameraService(
        HttpClient httpClient,
        IOptions<UnifiCameraSettings> settings,
        ILogger<UnifiCameraService> logger)
    {
        _httpClient = httpClient;
        _logger     = logger;

        _httpClient.BaseAddress = new Uri(settings.Value.NvrBaseUrl);

        // UniFi Protect uses cookie-based auth.
        _httpClient.DefaultRequestHeaders.Add("Cookie", $"TOKEN={settings.Value.ApiToken}");

        // The API only checks that a CSRF token header is present.
        _httpClient.DefaultRequestHeaders.Add("X-CSRF-Token", "SnapshotService");
    }

    public async Task<byte[]> CaptureFrameBytesAsync(string cameraRoomId, CancellationToken ct = default)
    {
        using var response = await _httpClient.GetAsync(cameraRoomId, ct);

        if (!response.IsSuccessStatusCode)
            throw new HttpRequestException(
                $"Unifi NVR returned {(int)response.StatusCode} for room '{cameraRoomId}'.");

        var bytes = await response.Content.ReadAsByteArrayAsync(ct);

        _logger.LogDebug("Snapshot received: {Bytes} bytes", bytes.Length);
        return bytes;
    }
}
