namespace MeetingRoomSystem.Services.Cameras;

public enum CameraProvider
{
    /// <summary>Downloads a snapshot from the room's camera URL, without authentication.</summary>
    HttpSnapshot,
    /// <summary>UniFi Protect NVR, authenticated with an API token.</summary>
    Unifi,
    /// <summary>Local webcam, for testing.</summary>
    Webcam,
}

public class CameraOptions
{
    public const string SectionName = "Camera";

    public CameraProvider Provider { get; set; } = CameraProvider.HttpSnapshot;

    /// <summary>For HttpSnapshot: accept self-signed certificates.</summary>
    public bool IgnoreSslErrors { get; set; } = true;

    /// <summary>For Webcam: which local device to open.</summary>
    public int WebcamDeviceIndex { get; set; }
}
