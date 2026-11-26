using Google.Apis.Auth.OAuth2;
using Google.Apis.Calendar.v3;
using Google.Apis.Services;
using Google.Apis.Util.Store;

namespace MeetingRoomSystem.Services.Calendar;

public interface IGoogleCalendarClientProvider
{
    Task<CalendarService> GetClientAsync(CancellationToken ct = default);
}

/// <summary>
/// Authorizes with Google once and reuses the client.
/// A failed authorization is not cached, so the next call tries again.
/// </summary>
public sealed class GoogleCalendarClientProvider : IGoogleCalendarClientProvider, IDisposable
{
    private const string CredentialsPath = "credentials.json";
    private const string TokenPath = "token.json";

    private readonly SemaphoreSlim _lock = new(1, 1);
    private CalendarService? _client;

    public async Task<CalendarService> GetClientAsync(CancellationToken ct = default)
    {
        await _lock.WaitAsync(ct);
        try
        {
            return _client ??= await CreateClientAsync(ct);
        }
        finally
        {
            _lock.Release();
        }
    }

    public void Dispose()
    {
        _client?.Dispose();
        _lock.Dispose();
    }

    private static async Task<CalendarService> CreateClientAsync(CancellationToken ct)
    {
        if (!File.Exists(CredentialsPath))
            throw new FileNotFoundException(
                $"credentials.json not found at '{CredentialsPath}'. " +
                "Download it from Google Cloud Console → Credentials.");

        await using var stream = new FileStream(CredentialsPath, FileMode.Open, FileAccess.Read);
        var secrets = await GoogleClientSecrets.FromStreamAsync(stream, ct);

        var credential = await GoogleWebAuthorizationBroker.AuthorizeAsync(
            secrets.Secrets,
            new[] { CalendarService.Scope.CalendarReadonly },
            "user",
            ct,
            new FileDataStore(TokenPath, true));

        return new CalendarService(new BaseClientService.Initializer
        {
            HttpClientInitializer = credential,
            ApplicationName       = "MeetingRoomSystem"
        });
    }
}
