using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using MeetingRoomSystem.Data;
using MeetingRoomSystem.Models;

namespace MeetingRoomSystem.Services.Seeding;

public class DatabaseInitializer
{
    private readonly AppDbContext _db;
    private readonly IReadOnlyList<RoomSeedOptions> _rooms;
    private readonly ILogger<DatabaseInitializer> _logger;

    public DatabaseInitializer(
        AppDbContext db,
        IOptions<List<RoomSeedOptions>> rooms,
        ILogger<DatabaseInitializer> logger)
    {
        _db     = db;
        _rooms  = rooms.Value;
        _logger = logger;
    }

    /// <summary>
    /// Applies migrations, then adds the configured rooms if the database has none.
    /// Existing rooms are never changed or deleted.
    /// </summary>
    public async Task InitializeAsync(CancellationToken ct = default)
    {
        await _db.Database.MigrateAsync(ct);

        if (!await _db.MeetingRooms.AnyAsync(ct))
        {
            _db.MeetingRooms.AddRange(_rooms.Select(ToRoom));
            await _db.SaveChangesAsync(ct);
            _logger.LogInformation("Seeded {Count} room(s) from configuration.", _rooms.Count);
        }

        _logger.LogInformation("Database ready.");
    }

    private static MeetingRoom ToRoom(RoomSeedOptions seed) => new()
    {
        Name           = seed.Name,
        Location       = seed.Floor,
        Capacity       = seed.Capacity,
        ResourceEmail  = seed.ResourceEmail,
        CalendarRoomId = NullIfBlank(seed.CalendarId),
        CameraRoomId   = NullIfBlank(seed.CameraSnapshotUrl),
    };

    // "No camera" must be stored as null: the unique index rejects repeated empty strings.
    private static string? NullIfBlank(string? value)
        => string.IsNullOrWhiteSpace(value) ? null : value;
}
