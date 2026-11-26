namespace MeetingRoomSystem.Services.Snapshots;

public class SnapshotSettings
{
    public const string SectionName = "SnapshotSettings";

    /// <summary>Keep the latest annotated image of each camera on disk.</summary>
    public bool SaveAnnotatedImages { get; set; } = true;
    public string Directory { get; set; } = "Snapshots";
}
