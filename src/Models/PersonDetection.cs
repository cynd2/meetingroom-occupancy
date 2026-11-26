namespace MeetingRoomSystem.Models;

/// <summary>A person found in an image. Box edges are normalized to 0.0–1.0.</summary>
public readonly record struct PersonDetection(
    float Confidence, float XMin, float YMin, float XMax, float YMax);
