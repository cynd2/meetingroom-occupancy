namespace MeetingRoomSystem.Models;

public class DetectionResult
{
    public int Id { get; set; }

    public string RoomId { get; set; } = string.Empty;
    public DateTime EvaluatedAt { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = string.Empty;
    public string? EventId { get; set; }
    public string? OrganizerEmail { get; set; }
    public int AnomalyMinutes { get; set; }
    public bool AlertSent { get; set; } = false;
    public DateTime? AlertSentAt { get; set; }
}
