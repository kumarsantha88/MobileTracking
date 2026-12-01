using System.Net.Http.Json;
using Tracking.Contracts;
namespace Tracking.Mobile;
public sealed class LocationShareService
{
    private CancellationTokenSource? _cts; private Task? _loop; private HttpClient? _http;
    public async Task<string> StartAsync(string baseUrl, string apiKey)
    {
        if (_loop is { IsCompleted: false }) return "Location sharing is already active.";
        var permission = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
        if (permission != PermissionStatus.Granted) throw new InvalidOperationException("Location permission was not granted.");
        var location = await Geolocation.Default.GetLocationAsync(new GeolocationRequest(GeolocationAccuracy.Best, TimeSpan.FromSeconds(10)));
        if (location is null) throw new InvalidOperationException("GPS location is unavailable.");
        _http = new HttpClient { BaseAddress = new Uri(baseUrl) }; _http.DefaultRequestHeaders.Add("X-Device-Key", apiKey);
        _cts = new CancellationTokenSource(); _loop = RunAsync(_cts.Token); return "Location sharing started. Keep this app open for reliable updates.";
    }
    private async Task RunAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            var loc = await Geolocation.Default.GetLocationAsync(new GeolocationRequest(GeolocationAccuracy.Best, TimeSpan.FromSeconds(10)), ct);
            if (loc is not null)
            {
                var request = new LocationUpdateRequest(loc.Latitude, loc.Longitude, loc.Accuracy, loc.Altitude, loc.Speed, loc.Timestamp, true);
                using var response = await _http!.PostAsJsonAsync("api/location", request, ct); response.EnsureSuccessStatusCode();
            }
            await Task.Delay(TimeSpan.FromSeconds(15), ct);
        }
    }
    public async Task StopAsync()
    {
        if (_cts is not null) { await _cts.CancelAsync(); try { if (_loop is not null) await _loop; } catch (OperationCanceledException) { } _cts.Dispose(); _cts = null; }
        if (_http is not null) { try { await _http.PostAsync("api/devices/stop-sharing", null); } catch { } _http.Dispose(); _http = null; }
    }
}
