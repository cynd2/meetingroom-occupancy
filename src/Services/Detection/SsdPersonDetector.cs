using System.Diagnostics;
using Microsoft.Extensions.Options;
using Microsoft.ML.OnnxRuntime;
using Microsoft.ML.OnnxRuntime.Tensors;
using OpenCvSharp;
using MeetingRoomSystem.Interfaces;
using MeetingRoomSystem.Models;

namespace MeetingRoomSystem.Services.Detection;

/// <summary>Person detection with an SSD MobileNet v1 ONNX model.</summary>
public sealed class SsdPersonDetector : IPersonDetector, IDisposable
{
    private readonly DetectionSettings _settings;
    private readonly ILogger<SsdPersonDetector> _logger;
    private readonly InferenceSession _session;
    private readonly string _inputNodeName;

    public SsdPersonDetector(IOptions<DetectionSettings> settings, ILogger<SsdPersonDetector> logger)
    {
        _settings = settings.Value;
        _logger   = logger;

        if (!File.Exists(_settings.ModelPath))
            throw new FileNotFoundException(
                $"ONNX model not found at '{_settings.ModelPath}'.");

        _logger.LogInformation("Loading SSD MobileNetV1 model from {Path}", _settings.ModelPath);

        _session       = new InferenceSession(_settings.ModelPath);
        _inputNodeName = _session.InputMetadata.Keys.First();

        _logger.LogInformation("Detection model loaded. Input node: '{NodeName}'", _inputNodeName);
    }

    public Task<IReadOnlyList<PersonDetection>> DetectAsync(byte[] imageBytes, CancellationToken ct = default)
        => Task.Run(() => Detect(imageBytes), ct);

    public void Dispose() => _session.Dispose();

    private IReadOnlyList<PersonDetection> Detect(byte[] imageBytes)
    {
        var stopwatch = Stopwatch.StartNew();
        using var image = Cv2.ImDecode(imageBytes, ImreadModes.Color);

        if (image.Empty())
        {
            _logger.LogWarning("ImDecode returned empty Mat — bytes may be corrupt");
            return [];
        }

        var inputs = new[] { NamedOnnxValue.CreateFromTensor(_inputNodeName, ToInputTensor(image)) };
        using var outputs = _session.Run(inputs);

        float[] Output(string name) =>
            outputs.First(o => o.Name == name).AsEnumerable<float>().ToArray();

        var people = ParsePeople(
            Output("detection_classes"), Output("detection_scores"), Output("detection_boxes"));

        _logger.LogInformation(
            "Detection complete — {Count} person(s) found (threshold={Threshold}) in {Ms} ms",
            people.Count, _settings.ConfidenceThreshold, stopwatch.ElapsedMilliseconds);

        return people;
    }

    // Resizes to the model's square input and converts OpenCV's BGR to RGB.
    private DenseTensor<byte> ToInputTensor(Mat image)
    {
        var size = _settings.ModelInputSize;
        using var resized = new Mat();
        Cv2.Resize(image, resized, new Size(size, size));

        var tensor = new DenseTensor<byte>(new[] { 1, size, size, 3 });
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                var pixel = resized.At<Vec3b>(y, x);
                tensor[0, y, x, 0] = pixel.Item2; // R
                tensor[0, y, x, 1] = pixel.Item1; // G
                tensor[0, y, x, 2] = pixel.Item0; // B
            }

        return tensor;
    }

    // Boxes are flattened as [ymin, xmin, ymax, xmax] per candidate.
    private List<PersonDetection> ParsePeople(float[] classes, float[] scores, float[] boxes)
    {
        var people = new List<PersonDetection>();

        for (int i = 0; i < scores.Length; i++)
        {
            if ((int)classes[i] != _settings.PersonClassId) continue;
            if (scores[i] < _settings.ConfidenceThreshold) continue;

            people.Add(new PersonDetection(
                Confidence: scores[i],
                XMin: boxes[i * 4 + 1],
                YMin: boxes[i * 4 + 0],
                XMax: boxes[i * 4 + 3],
                YMax: boxes[i * 4 + 2]));
        }

        return people;
    }
}
