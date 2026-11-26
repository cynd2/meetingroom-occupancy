namespace MeetingRoomSystem.Models;

public enum RoomStatus
{
    Free,
    Occupied,
    /// <summary>Booked, but the camera sees nobody.</summary>
    Ghost,
    /// <summary>Not booked, but the camera sees someone.</summary>
    Squatter,
}
