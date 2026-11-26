using MeetingRoomSystem.Data.Repositories;
using MeetingRoomSystem.Interfaces;
using MeetingRoomSystem.Models;

namespace MeetingRoomSystem.Services.Snapshots;

public interface ISnapshotService
{
    /// <summary>Captures a room, detects people, and stores the result.</summary>
    Task ProcessRoomAsync(string cameraRoomId, CancellationToken ct = default);
}

public class SnapshotService : ISnapshotService
{
    // A person is detected if any frame of a cycle contains one.
    private const int FramesPerCycle = 3;
    private static readonly TimeSpan FrameDelay = TimeSpan.FromSeconds(2);

    // Placeholder stored for a positive detection (not the model's actual score).
    private const float PositiveConfidence = 0.85f;

    private readonly ICameraService _camera;
    private readonly IPersonDetector _detector;
    private readonly ISnapshotAnnotator _annotator;
    private readonly ISnapshotRepository _snapshots;
    private readonly IRoomRepository _rooms;
    private readonly TimeProvider _clock;
    private readonly ILogger<SnapshotService> _logger;

    public SnapshotService(
        ICameraService camera,
        IPersonDetector detector,
        ISnapshotAnnotator annotator,
        ISnapshotRepository snapshots,
        IRoomRepository rooms,
        TimeProvider clock,
        ILogger<SnapshotService> logger)
    {
        _camera    = camera;
        _detector  = detector;
        _annotator = annotator;
        _snapshots = snapshots;
        _rooms     = rooms;
        _clock     = clock;
        _logger    = logger;
    }

    public async Task ProcessRoomAsync(string cameraRoomId, CancellationToken ct = default)
    {
        var best = await CaptureBestFrameAsync(cameraRoomId, ct);
        var cameraAvailable = best is not null;
        var personDetected = best?.HasPerson == true;

        var imagePath = await TrySaveImageAsync(best, cameraRoomId, ct);
        var now = _clock.GetUtcNow().UtcDateTime;

        await _snapshots.AddAsync(new RoomSnapshot
        {
            RoomId              = cameraRoomId,
            CapturedAt          = now,
            FramePath           = imagePath,
            PersonDetected      = personDetected,
            DetectionConfidence = personDetected ? PositiveConfidence : 0f,
            CameraAvailable     = cameraAvailable,
        }, ct);

        // An unreachable camera says nothing about occupancy, so the room keeps its last state.
        if (!cameraAvailable)
        {
            _logger.LogWarning("All {Total} frames failed for {RoomId} — camera unavailable",
                FramesPerCycle, cameraRoomId);
            return;
        }

        await _rooms.UpdateOccupancyAsync(cameraRoomId, personDetected, now, ct);

        _logger.LogInformation("Room {RoomId}: {Status}",
            cameraRoomId, personDetected ? "OCCUPIED" : "EMPTY");
    }

    // Captures several frames and returns the first one with a person, or else the
    // first captured frame. Null means the camera could not be reached.
    private async Task<Frame?> CaptureBestFrameAsync(string cameraRoomId, CancellationToken ct)
    {
        Frame? best = null;

        for (int number = 1; number <= FramesPerCycle; number++)
        {
            if (number > 1) await Task.Delay(FrameDelay, ct);

            var image = await TryCaptureAsync(cameraRoomId, number, ct);
            if (image is null) continue;

            var frame = new Frame(image, await TryDetectAsync(image, cameraRoomId, number, ct));

            if (best is null || (frame.HasPerson && !best.HasPerson))
                best = frame;
        }

        return best;
    }

    private async Task<byte[]?> TryCaptureAsync(string cameraRoomId, int number, CancellationToken ct)
    {
        try
        {
            return await _camera.CaptureFrameBytesAsync(cameraRoomId, ct);
        }
        catch (Exception ex) when (!ct.IsCancellationRequested)
        {
            _logger.LogWarning(ex, "Frame {Frame}/{Total} capture failed for {RoomId}",
                number, FramesPerCycle, cameraRoomId);
            return null;
        }
    }

    private async Task<IReadOnlyList<PersonDetection>?> TryDetectAsync(
        byte[] image, string cameraRoomId, int number, CancellationToken ct)
    {
        try
        {
            return await _detector.DetectAsync(image, ct);
        }
        catch (Exception ex) when (!ct.IsCancellationRequested)
        {
            _logger.LogWarning(ex, "Detection failed on frame {Frame} for {RoomId}", number, cameraRoomId);
            return null;
        }
    }

    private async Task<string> TrySaveImageAsync(Frame? frame, string cameraRoomId, CancellationToken ct)
    {
        if (frame?.Detections is null) return string.Empty;

        try
        {
            return await _annotator.SaveAsync(frame.Image, frame.Detections, cameraRoomId, ct);
        }
        catch (Exception ex) when (!ct.IsCancellationRequested)
        {
            _logger.LogWarning(ex, "Annotated snapshot save failed for {RoomId}", cameraRoomId);
            return string.Empty;
        }
    }

    /// <param name="Detections">Null if detection failed on this frame.</param>
    private sealed record Frame(byte[] Image, IReadOnlyList<PersonDetection>? Detections)
    {
        public bool HasPerson => Detections is { Count: > 0 };
    }
}
