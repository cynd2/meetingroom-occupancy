using MeetingRoomSystem.Contracts;

namespace MeetingRoomSystem.Services.Dashboard;

public interface IRoomDashboardService
{
    Task<DashboardResponse> GetDashboardAsync(CancellationToken ct = default);

    /// <returns>Null if the room does not exist.</returns>
    Task<RoomDetailResponse?> GetRoomAsync(int id, CancellationToken ct = default);

    /// <summary>Raw anomaly calculation data per room, for troubleshooting.</summary>
    Task<IReadOnlyList<RoomDiagnosticsResponse>> GetDiagnosticsAsync(CancellationToken ct = default);
}
