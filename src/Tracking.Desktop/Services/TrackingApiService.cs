using System.IO;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.SignalR.Client;
using Tracking.Contracts;
namespace Tracking.Desktop.Services;
public sealed class TrackingApiService : IAsyncDisposable
{
    private readonly HttpClient _http = new();
    private readonly string _baseUrl;
    private readonly string _adminKey;
    private HubConnection? _hub;
    public TrackingApiService()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        using var doc = JsonDocument.Parse(File.ReadAllText(path));
        _baseUrl = doc.RootElement.GetProperty("ApiBaseUrl").GetString()!;
        _adminKey = doc.RootElement.GetProperty("AdminApiKey").GetString()!;
        _http.BaseAddress = new Uri(_baseUrl); _http.DefaultRequestHeaders.Add("X-Admin-Key", _adminKey);
    }


    public async Task<IReadOnlyList<DeviceDto>> GetDevicesAsync(CancellationToken ct = default) => await _http.GetFromJsonAsync<List<DeviceDto>>("api/devices", ct) ?? [];
    public async Task StartLiveUpdatesAsync(Func<LocationDto, Task> onLocation)
    {
        if (_hub is not null) return;
        _hub = new HubConnectionBuilder().WithUrl(new Uri(new Uri(_baseUrl), "hubs/location"), options => options.Headers.Add("X-Admin-Key", _adminKey)).WithAutomaticReconnect().Build();
        _hub.On<LocationDto>("LocationUpdated", onLocation);
        await _hub.StartAsync();
    }
    public async ValueTask DisposeAsync()
    {
        if (_hub is not null) await _hub.DisposeAsync();
        _http.Dispose();
    }
}
