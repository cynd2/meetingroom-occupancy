using Microsoft.EntityFrameworkCore;
using MeetingRoomSystem.Data;
using MeetingRoomSystem.Data.Repositories;
using MeetingRoomSystem.Interfaces;
using MeetingRoomSystem.Services.Calendar;
using MeetingRoomSystem.Services.Cameras;
using MeetingRoomSystem.Services.Dashboard;
using MeetingRoomSystem.Services.Detection;
using MeetingRoomSystem.Services.Seeding;
using MeetingRoomSystem.Services.Snapshots;
using MeetingRoomSystem.Workers;

namespace MeetingRoomSystem.Extensions;

/// <summary>Dependency registration, one method per feature.</summary>
public static class ServiceCollectionExtensions
{
    private static readonly TimeSpan CameraTimeout = TimeSpan.FromSeconds(10);

    public static IServiceCollection AddPersistence(
        this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(o => o.UseSqlite(DatabaseLocation.ConnectionString));

        services.AddScoped<IRoomRepository, RoomRepository>();
        services.AddScoped<IBookingRepository, BookingRepository>();
        services.AddScoped<ISnapshotRepository, SnapshotRepository>();
        services.AddScoped<IDetectionResultRepository, DetectionResultRepository>();

        services.Configure<List<RoomSeedOptions>>(configuration.GetSection(RoomSeedOptions.SectionName));
        services.AddScoped<DatabaseInitializer>();

        return services;
    }

    public static IServiceCollection AddDashboard(this IServiceCollection services)
        => services.AddScoped<IRoomDashboardService, RoomDashboardService>();

    public static IServiceCollection AddCalendarSync(this IServiceCollection services)
    {
        services.AddSingleton<IGoogleCalendarClientProvider, GoogleCalendarClientProvider>();
        services.AddScoped<ICalendarService, GoogleCalendarService>();
        services.AddScoped<ICalendarSyncService, CalendarSyncService>();
        services.AddHostedService<CalendarSyncWorker>();

        return services;
    }

    public static IServiceCollection AddCameraMonitoring(
        this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<DetectionSettings>(configuration.GetSection(DetectionSettings.SectionName));
        services.Configure<SnapshotSettings>(configuration.GetSection(SnapshotSettings.SectionName));

        services.AddSingleton<IPersonDetector, SsdPersonDetector>();
        services.AddSingleton<ISnapshotAnnotator, OpenCvSnapshotAnnotator>();
        services.AddScoped<ISnapshotService, SnapshotService>();
        services.AddCameraProvider(configuration);
        services.AddHostedService<CameraWorker>();

        return services;
    }

    // To support another camera type, implement ICameraService and add a case here.
    private static void AddCameraProvider(this IServiceCollection services, IConfiguration configuration)
    {
        var section = configuration.GetSection(CameraOptions.SectionName);
        services.Configure<CameraOptions>(section);
        var options = section.Get<CameraOptions>() ?? new CameraOptions();

        switch (options.Provider)
        {
            case CameraProvider.HttpSnapshot:
                services.AddHttpClient<ICameraService, HttpSnapshotCameraService>(c => c.Timeout = CameraTimeout)
                    .ConfigurePrimaryHttpMessageHandler(() => CreateHandler(options.IgnoreSslErrors));
                break;

            case CameraProvider.Unifi:
                var unifiSection = configuration.GetSection(UnifiCameraSettings.SectionName);
                services.Configure<UnifiCameraSettings>(unifiSection);
                var unifi = unifiSection.Get<UnifiCameraSettings>() ?? new UnifiCameraSettings();

                services.AddHttpClient<ICameraService, UnifiCameraService>(c => c.Timeout = CameraTimeout)
                    .ConfigurePrimaryHttpMessageHandler(() => CreateHandler(unifi.IgnoreSslErrors));
                break;

            case CameraProvider.Webcam:
                services.AddSingleton<ICameraService, WebcamCameraService>();
                break;

            default:
                throw new InvalidOperationException($"Unknown camera provider '{options.Provider}'.");
        }
    }

    private static HttpClientHandler CreateHandler(bool ignoreSslErrors)
    {
        var handler = new HttpClientHandler();
        if (ignoreSslErrors)
            handler.ServerCertificateCustomValidationCallback =
                HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;

        return handler;
    }
}
