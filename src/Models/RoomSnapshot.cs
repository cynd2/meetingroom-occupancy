namespace MeetingRoomSystem.Models;

public class RoomSnapshot
{
    public int Id { get; set; }
    public string RoomId { get; set; } = string.Empty;
    public bool PersonDetected { get; set; }
    public float DetectionConfidence { get; set; }
    public bool CameraAvailable { get; set; }
    public DateTime CapturedAt { get; set; } = DateTime.UtcNow;
    public string FramePath { get; set; } = string.Empty;

    /// <summary>Unused legacy column (never written). Use <see cref="CapturedAt"/>.</summary>
    public DateTime Timestamp { get; set; }
}
