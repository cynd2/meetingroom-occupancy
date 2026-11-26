namespace MeetingRoomSystem.Workers;

/// <summary>
/// Processes every room on a fixed interval. Each room gets its own DI scope,
/// and a failure in one room never stops the others.
/// </summary>
public abstract class PeriodicRoomWorker : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly TimeSpan _interval;
    private readonly ILogger _logger;

    protected PeriodicRoomWorker(IServiceScopeFactory scopeFactory, TimeSpan interval, ILogger logger)
    {
        _scopeFactory = scopeFactory;
        _interval     = interval;
        _logger       = logger;
    }

    /// <summary>Room IDs to process, read at the start of every cycle.</summary>
    protected abstract Task<List<string>> GetRoomIdsAsync(IServiceProvider services, CancellationToken ct);

    protected abstract Task ProcessRoomAsync(IServiceProvider services, string roomId, CancellationToken ct);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var worker = GetType().Name;
        _logger.LogInformation("{Worker} started — every {Interval}", worker, _interval);

        try
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                await RunCycleAsync(worker, stoppingToken);
                await Task.Delay(_interval, stoppingToken);
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            // Normal shutdown.
        }

        _logger.LogInformation("{Worker} stopped.", worker);
    }

    private async Task RunCycleAsync(string worker, CancellationToken ct)
    {
        List<string> roomIds;
        try
        {
            using var scope = _scopeFactory.CreateScope();
            roomIds = await GetRoomIdsAsync(scope.ServiceProvider, ct);
        }
        catch (Exception ex) when (!ct.IsCancellationRequested)
        {
            _logger.LogError(ex, "{Worker} could not load the room list", worker);
            return;
        }

        _logger.LogInformation("{Worker} cycle: {Count} room(s)", worker, roomIds.Count);

        foreach (var roomId in roomIds)
        {
            ct.ThrowIfCancellationRequested();

            try
            {
                using var scope = _scopeFactory.CreateScope();
                await ProcessRoomAsync(scope.ServiceProvider, roomId, ct);
            }
            catch (Exception ex) when (!ct.IsCancellationRequested)
            {
                _logger.LogError(ex, "{Worker} error for room {RoomId}", worker, roomId);
            }
        }
    }
}
