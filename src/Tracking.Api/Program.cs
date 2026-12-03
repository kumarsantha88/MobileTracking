using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Tracking.Api.Data;
using Tracking.Api.Hubs;
using Tracking.Api.Security;
using Tracking.Contracts;
using System.Security.Cryptography;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<TrackingDbContext>(o => o.UseSqlServer(builder.Configuration.GetConnectionString("TrackingDb")));
builder.Services.AddSignalR();
var app = builder.Build();
app.Use(async (context, next) =>
{
    if (context.Request.Path.StartsWithSegments("/hubs/location"))
    {
        var configured = app.Configuration["Security:AdminApiKey"];
        if (string.IsNullOrWhiteSpace(configured) || !context.Request.Headers.TryGetValue("X-Admin-Key", out var supplied) || supplied.ToString() != configured)
        { context.Response.StatusCode = StatusCodes.Status401Unauthorized; return; }
    }
    await next();
});
app.MapGet("/health", () => Results.Ok(new { status = "ok", utc = DateTimeOffset.UtcNow }));
app.MapPost("/api/devices/register", async (RegisterDeviceRequest request, TrackingDbContext db) =>
{
    if (string.IsNullOrWhiteSpace(request.MobileNumber) || string.IsNullOrWhiteSpace(request.DeviceName)) return Results.BadRequest("Mobile number and device name are required.");
    if (request.MobileNumber.Length > 24 || request.DeviceName.Length > 100) return Results.BadRequest("Input too long.");
    var key = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
    var device = new TrackedDevice { MobileNumber = request.MobileNumber.Trim(), DeviceName = request.DeviceName.Trim(), ApiKeyHash = ApiKey.Hash(key) };
    db.Devices.Add(device); await db.SaveChangesAsync();
    return Results.Ok(new RegisterDeviceResponse(device.Id, key));
});
app.MapPost("/api/location", async (HttpContext ctx, LocationUpdateRequest request, TrackingDbContext db, Microsoft.AspNetCore.SignalR.IHubContext<LocationHub> hub) =>
{
    var device = await ApiKey.GetDeviceAsync(ctx, db);
    if (device is null) return Results.Unauthorized();
    if (!request.SharingConsent) { device.IsSharing = false; device.LastSeenUtc = DateTimeOffset.UtcNow; await db.SaveChangesAsync(); return Results.Ok(new { sharing = false }); }
    if (request.Latitude is < -90 or > 90 || request.Longitude is < -180 or > 180) return Results.BadRequest("Invalid coordinates.");
    device.IsSharing = true; device.LastSeenUtc = DateTimeOffset.UtcNow;
    var record = new LocationRecord { DeviceId = device.Id, Latitude = request.Latitude, Longitude = request.Longitude, AccuracyMeters = request.AccuracyMeters, AltitudeMeters = request.AltitudeMeters, SpeedMetersPerSecond = request.SpeedMetersPerSecond, RecordedAtUtc = request.RecordedAtUtc };
    db.Locations.Add(record); await db.SaveChangesAsync();
    var dto = new LocationDto(record.Id, device.Id, record.Latitude, record.Longitude, record.AccuracyMeters, record.RecordedAtUtc);
    await hub.Clients.All.SendAsync("LocationUpdated", dto);
    return Results.Ok(dto);
});
app.MapPost("/api/devices/stop-sharing", async (HttpContext ctx, TrackingDbContext db) =>
{
    var device = await ApiKey.GetDeviceAsync(ctx, db); if (device is null) return Results.Unauthorized();
    device.IsSharing = false; device.LastSeenUtc = DateTimeOffset.UtcNow; await db.SaveChangesAsync(); return Results.Ok();
});
app.MapGet("/api/devices", async (HttpContext ctx, TrackingDbContext db, IConfiguration config) =>
{
    if (!IsAdmin(ctx, config)) return Results.Unauthorized();
    var devices = await db.Devices.AsNoTracking().Select(d => new { d.Id, d.MobileNumber, d.DeviceName, d.IsSharing, d.LastSeenUtc }).ToListAsync();
    var result = new List<DeviceDto>();
    foreach (var d in devices) { var loc = await db.Locations.AsNoTracking().Where(x => x.DeviceId == d.Id).OrderByDescending(x => x.RecordedAtUtc).FirstOrDefaultAsync(); result.Add(new DeviceDto(d.Id, d.MobileNumber, d.DeviceName, d.IsSharing, d.LastSeenUtc, loc?.Latitude, loc?.Longitude)); }
    return Results.Ok(result);
});
app.MapGet("/api/devices/{id:guid}/history", async (Guid id, DateTimeOffset? from, DateTimeOffset? to, HttpContext ctx, TrackingDbContext db, IConfiguration config) =>
{
    if (!IsAdmin(ctx, config)) return Results.Unauthorized();
    var query = db.Locations.AsNoTracking().Where(x => x.DeviceId == id);
    if (from.HasValue) query = query.Where(x => x.RecordedAtUtc >= from.Value);
    if (to.HasValue) query = query.Where(x => x.RecordedAtUtc <= to.Value);
    var rows = await query.OrderByDescending(x => x.RecordedAtUtc).Take(5000).Select(x => new LocationDto(x.Id, x.DeviceId, x.Latitude, x.Longitude, x.AccuracyMeters, x.RecordedAtUtc)).ToListAsync();
    return Results.Ok(rows);
});
app.MapHub<LocationHub>("/hubs/location");
app.Run();
static bool IsAdmin(HttpContext ctx, IConfiguration config) => ctx.Request.Headers.TryGetValue("X-Admin-Key", out var key) && !string.IsNullOrWhiteSpace(config["Security:AdminApiKey"]) && key.ToString() == config["Security:AdminApiKey"];
