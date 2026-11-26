using Microsoft.EntityFrameworkCore;
using MeetingRoomSystem.Models;

namespace MeetingRoomSystem.Data.Repositories;

public class BookingRepository : IBookingRepository
{
    private readonly AppDbContext _db;
    private readonly ILogger<BookingRepository> _logger;

    public BookingRepository(AppDbContext db, ILogger<BookingRepository> logger)
    {
        _db     = db;
        _logger = logger;
    }

    public async Task UpsertAsync(Booking booking, CancellationToken ct = default)
    {
        var existing = await _db.CalendarBookings
            .FirstOrDefaultAsync(b => b.EventId == booking.EventId, ct);

        if (existing is null)
        {
            _db.CalendarBookings.Add(booking);
            _logger.LogDebug("Inserting new booking {EventId}: '{Title}'",
                booking.EventId, booking.Title);
        }
        else
        {
            existing.Title          = booking.Title;
            existing.StartTime      = booking.StartTime;
            existing.EndTime        = booking.EndTime;
            existing.Status         = booking.Status;
            existing.OrganizerEmail = booking.OrganizerEmail;
            existing.OrganizerName  = booking.OrganizerName;
            existing.LastSyncedAt   = DateTime.UtcNow;

            _logger.LogDebug("Updating booking {EventId}: '{Title}'",
                booking.EventId, booking.Title);
        }

        await _db.SaveChangesAsync(ct);
    }

    public async Task<Dictionary<string, Booking>> GetNextByRoomAsync(
        IReadOnlyCollection<string> roomIds, DateTime after, CancellationToken ct = default)
    {
        var upcoming = await _db.CalendarBookings
            .AsNoTracking()
            .Where(b => roomIds.Contains(b.RoomId)
                     && b.StartTime > after
                     && b.Status == BookingStatuses.Confirmed)
            .OrderBy(b => b.StartTime)
            .ToListAsync(ct);

        return upcoming
            .GroupBy(b => b.RoomId)
            .ToDictionary(g => g.Key, g => g.First());
    }
}
