using MeetingRoomSystem.Models;

namespace MeetingRoomSystem.Services.Dashboard;

public static class AnomalyCalculator
{
    // A single contradicting reading is treated as model noise.
    private const int ToleratedConsecutiveMismatches = 1;

    /// <summary>How long a ghost or squatter state has lasted; 0 for normal states.</summary>
    public static int GetAnomalyMinutes(
        RoomStatus status, IEnumerable<RoomSnapshot> snapshots, DateTime utcNow) => status switch
    {
        RoomStatus.Ghost    => MinutesInState(snapshots, personPresent: false, utcNow),
        RoomStatus.Squatter => MinutesInState(snapshots, personPresent: true,  utcNow),
        _                   => 0,
    };

    // Walks backward through reliable snapshots until the state truly changed.
    // Uses capture timestamps rather than counting snapshots, so the result stays
    // accurate when camera cycles are not exactly one minute apart.
    private static int MinutesInState(
        IEnumerable<RoomSnapshot> snapshots, bool personPresent, DateTime utcNow)
    {
        var newestFirst = snapshots
            .Where(s => s.CameraAvailable)
            .OrderByDescending(s => s.CapturedAt)
            .ToList();

        // The most recent snapshot must already match, otherwise there is no anomaly yet.
        if (newestFirst.Count == 0 || newestFirst[0].PersonDetected != personPresent) return 0;

        var stateSince = newestFirst[0].CapturedAt;
        var consecutiveMismatches = 0;

        foreach (var snapshot in newestFirst)
        {
            if (snapshot.PersonDetected == personPresent)
            {
                stateSince = snapshot.CapturedAt;
                consecutiveMismatches = 0;
            }
            else if (++consecutiveMismatches > ToleratedConsecutiveMismatches)
            {
                break;
            }
        }

        return (int)(utcNow - stateSince).TotalMinutes;
    }
}
