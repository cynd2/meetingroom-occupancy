using MeetingRoomSystem.Models;

namespace MeetingRoomSystem.Data.Repositories;

public interface ISnapshotRepository
{
    Task AddAsync(RoomSnapshot snapshot, CancellationToken ct = default);

    /// <summary>Snapshots captured since <paramref name="since"/>, grouped by camera, oldest first.</summary>
    Task<ILookup<string, RoomSnapshot>> GetSinceAsync(
        IReadOnlyCollection<string> cameraRoomIds, DateTime since, CancellationToken ct = default);

    /// <summary>The newest <paramref name="count"/> snapshots of one camera, oldest first.</summary>
    Task<List<RoomSnapshot>> GetRecentAsync(string cameraRoomId, int count, CancellationToken ct = default);
}
