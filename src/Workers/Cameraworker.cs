using MeetingRoomSystem.Data.Repositories;
using MeetingRoomSystem.Services.Snapshots;

namespace MeetingRoomSystem.Workers;

/// <summary>Checks every room with a camera for people.</summary>
public class CameraWorker : PeriodicRoomWorker
{
    public CameraWorker(IServiceScopeFactory scopeFactory, ILogger<CameraWorker> logger)
        : base(scopeFactory, TimeSpan.FromSeconds(60), logger) { }

    protected override Task<List<string>> GetRoomIdsAsync(IServiceProvider services, CancellationToken ct)
        => services.GetRequiredService<IRoomRepository>().GetCameraRoomIdsAsync(ct);

    protected override Task ProcessRoomAsync(IServiceProvider services, string roomId, CancellationToken ct)
        => services.GetRequiredService<ISnapshotService>().ProcessRoomAsync(roomId, ct);
}
