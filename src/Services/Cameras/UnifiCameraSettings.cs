namespace MeetingRoomSystem.Services.Cameras;

public class UnifiCameraSettings
{
    public const string SectionName = "UnifiCameraSettings";

    public string NvrBaseUrl { get; set; } = string.Empty;
    public string ApiToken { get; set; } = string.Empty;

    /// <summary>Accept the NVR's self-signed certificate.</summary>
    public bool IgnoreSslErrors { get; set; } = true;
}
