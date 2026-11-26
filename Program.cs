using MeetingRoomSystem.Extensions;
using MeetingRoomSystem.Services.Seeding;

var builder = WebApplication.CreateBuilder(args);

// Private values (camera URLs, tokens, calendar IDs) belong in this git-ignored file.
builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: false);

builder.Services.AddSingleton(TimeProvider.System);
builder.Services
    .AddPersistence(builder.Configuration)
    .AddDashboard()
    .AddCalendarSync()
    .AddCameraMonitoring(builder.Configuration);

builder.Services.AddControllers();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
    await scope.ServiceProvider.GetRequiredService<DatabaseInitializer>().InitializeAsync();

app.UseDefaultFiles();
app.UseStaticFiles();
app.MapControllers();

await app.RunAsync();
