namespace MeetingRoomSystem.Data;

public static class DatabaseLocation
{
    /// <summary>SQLite database file in the working directory.</summary>
    public static string ConnectionString =>
        $"Data Source={Path.Combine(Directory.GetCurrentDirectory(), "meetingrooms.db")}";
}
