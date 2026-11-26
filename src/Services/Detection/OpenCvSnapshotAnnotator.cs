using Microsoft.Extensions.Options;
using OpenCvSharp;
using MeetingRoomSystem.Interfaces;
using MeetingRoomSystem.Models;
using MeetingRoomSystem.Services.Snapshots;

namespace MeetingRoomSystem.Services.Detection;

/// <summary>
/// Draws bounding boxes on a snapshot and saves it.
/// Only the latest image per camera is kept.
/// </summary>
public class OpenCvSnapshotAnnotator : ISnapshotAnnotator
{
    private readonly SnapshotSettings _settings;
    private readonly ILogger<OpenCvSnapshotAnnotator> _logger;

    public OpenCvSnapshotAnnotator(
        IOptions<SnapshotSettings> settings, ILogger<OpenCvSnapshotAnnotator> logger)
    {
        _settings = settings.Value;
        _logger   = logger;
    }

    public Task<string> SaveAsync(
        byte[] imageBytes,
        IReadOnlyList<PersonDetection> detections,
        string cameraRoomId,
        CancellationToken ct = default)
        => _settings.SaveAnnotatedImages
            ? Task.Run(() => Save(imageBytes, detections, cameraRoomId), ct)
            : Task.FromResult(string.Empty);

    private string Save(
        byte[] imageBytes, IReadOnlyList<PersonDetection> detections, string cameraRoomId)
    {
        using var image = Cv2.ImDecode(imageBytes, ImreadModes.Color);
        if (image.Empty()) return string.Empty;

        foreach (var detection in detections)
            DrawBox(image, detection);

        var label = detections.Count > 0 ? $"OCCUPIED ({detections.Count} person(s))" : "EMPTY";
        var color = detections.Count > 0 ? Scalar.Red : Scalar.Green;
        Cv2.PutText(image, label, new Point(10, 30), HersheyFonts.HersheySimplex, 0.9, color, 2);

        Directory.CreateDirectory(_settings.Directory);
        var path = Path.Combine(_settings.Directory, $"{GetCameraLabel(cameraRoomId)}_latest.jpg");
        Cv2.ImWrite(path, image);

        _logger.LogInformation("Annotated snapshot saved → {Path} ({Label})", path, label);
        return path;
    }

    private static void DrawBox(Mat image, PersonDetection detection)
    {
        int width = image.Width;
        int height = image.Height;

        int x = Math.Clamp((int)(detection.XMin * width), 0, width - 1);
        int y = Math.Clamp((int)(detection.YMin * height), 0, height - 1);
        int boxWidth = Math.Clamp((int)((detection.XMax - detection.XMin) * width), 1, width - x);
        int boxHeight = Math.Clamp((int)((detection.YMax - detection.YMin) * height), 1, height - y);

        Cv2.Rectangle(image, new Rect(x, y, boxWidth, boxHeight), Scalar.Red, 2);
        Cv2.PutText(image, $"{detection.Confidence:P0}",
            new Point(x, Math.Max(y - 6, 12)),
            HersheyFonts.HersheySimplex, 0.5, Scalar.Red, 1);
    }

    // The camera ID is the URL segment just before "snapshot".
    private static string GetCameraLabel(string cameraRoomId)
    {
        var segments = cameraRoomId.TrimEnd('/').Split('/');
        return segments.Length >= 2 ? segments[^2] : segments[^1];
    }
}
