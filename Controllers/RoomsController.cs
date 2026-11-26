using Microsoft.AspNetCore.Mvc;
using MeetingRoomSystem.Contracts;
using MeetingRoomSystem.Services.Dashboard;

namespace MeetingRoomSystem.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomsController : ControllerBase
{
    private readonly IRoomDashboardService _dashboard;

    public RoomsController(IRoomDashboardService dashboard) => _dashboard = dashboard;

    // GET /api/rooms
    [HttpGet]
    public async Task<ActionResult<DashboardResponse>> GetAllRooms(CancellationToken ct)
        => await _dashboard.GetDashboardAsync(ct);

    // GET /api/rooms/{id} — one room's latest verdict and last 15 camera detections
    [HttpGet("{id:int}")]
    public async Task<ActionResult<RoomDetailResponse>> GetRoom(int id, CancellationToken ct)
    {
        var room = await _dashboard.GetRoomAsync(id, ct);
        return room is null ? NotFound() : room;
    }

    // GET /api/rooms/debug — temporary troubleshooting view
    [HttpGet("debug")]
    public async Task<ActionResult<IReadOnlyList<RoomDiagnosticsResponse>>> GetDebug(CancellationToken ct)
        => Ok(await _dashboard.GetDiagnosticsAsync(ct));
}
