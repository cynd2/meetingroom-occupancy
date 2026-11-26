namespace MeetingRoomSystem.Contracts;

// Shapes returned by /api/rooms. Property names are serialized in camelCase
// and are read by the React dashboard, so rename them in both places.

public record DashboardResponse(DashboardSummary Summary, IReadOnlyList<FloorResponse> Floors);

public record DashboardSummary(int Total, int Free, int Occupied);

public record FloorResponse(string Label, IReadOnlyList<RoomCardResponse> Rooms);

public record RoomCardResponse(
    int Id,
    string Name,
    string Floor,
    int Seats,
    string Email,
    string Status,
    string? LastChecked,
    CurrentBookingResponse? CurrentBooking,
    NextBookingResponse? NextBooking,
    int? EmptyForMins,
    int? OccupiedForMins,
    IReadOnlyList<ActivityPoint> Activity,
    IReadOnlyList<string> TimeLabels,
    string? CalendarId);

public record CurrentBookingResponse(string BookedBy, string StartsAt, string EndsAt, int MinsLeft);

public record NextBookingResponse(string Range, string BeginAt, int MinsLeft);

/// <param name="T">Capture time (HH.mm, office time).</param>
/// <param name="V">1 if a person was detected, otherwise 0.</param>
public record ActivityPoint(string T, int V);

public record RoomDetailResponse(
    RoomInfoResponse Room,
    VerdictResponse? LatestVerdict,
    IReadOnlyList<ActivityPoint> Activity);

public record RoomInfoResponse(int Id, string Name, string Floor, int Seats, string Email, string Status);

public record VerdictResponse(string Status, DateTime EvaluatedAt, int AnomalyMinutes);

public record RoomDiagnosticsResponse(
    string Name,
    string Status,
    bool IsOccupied,
    bool IsBooked,
    string? BookingId,
    bool? BookingActive,
    string BookingEnd,
    int SnapshotCount,
    int AnomalyMinutes,
    bool? LastSnapPersonDetected,
    bool? LastSnapCameraAvailable,
    string LastSnapTime,
    string? CameraRoomId);
