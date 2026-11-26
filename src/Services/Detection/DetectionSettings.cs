namespace MeetingRoomSystem.Services.Detection;

public class DetectionSettings
{
    public const string SectionName = "DetectionSettings";

    public string ModelPath { get; set; } = "Models/ssd_mobilenet_v1_12.onnx";
    public float ConfidenceThreshold { get; set; } = 0.5f;
    public int PersonClassId { get; set; } = 1;
    public int ModelInputSize { get; set; } = 300;
}
