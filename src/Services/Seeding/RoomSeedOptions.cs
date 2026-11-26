namespace MeetingRoomSystem.Services.Seeding;

/// <summary>One entry of the "Rooms" list in appsettings.json.</summary>
public class RoomSeedOptions
{
    public const string SectionName = "Rooms";

    public string Name { get; set; } = string.Empty;
    public string Floor { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public string ResourceEmail { get; set; } = string.Empty;
    public string? CalendarId { get; set; }
    public string? CameraSnapshotUrl { get; set; }
}
