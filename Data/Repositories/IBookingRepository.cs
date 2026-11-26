using MeetingRoomSystem.Models;

namespace MeetingRoomSystem.Data.Repositories;

public interface IBookingRepository
{
    Task UpsertAsync(Booking booking, CancellationToken ct = default);

    /// <summary>The next confirmed booking after <paramref name="after"/> for each room that has one.</summary>
    Task<Dictionary<string, Booking>> GetNextByRoomAsync(
        IReadOnlyCollection<string> roomIds, DateTime after, CancellationToken ct = default);
}
