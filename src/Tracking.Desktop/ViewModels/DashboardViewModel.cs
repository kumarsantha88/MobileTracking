using Prism.Mvvm;
using Prism.Commands;
using System.Collections.ObjectModel;
using Tracking.Contracts;
using Tracking.Desktop.Services;
namespace Tracking.Desktop.ViewModels;
public sealed class DashboardViewModel : BindableBase
{
    private readonly TrackingApiService _api;
    private string _statusMessage = "Connect to the API to load consented devices.";
    private DeviceDto? _selectedDevice;
    public ObservableCollection<DeviceDto> Devices { get; } = new();
    public string StatusMessage { get => _statusMessage; set => SetProperty(ref _statusMessage, value); }
    public DeviceDto? SelectedDevice { get => _selectedDevice; set => SetProperty(ref _selectedDevice, value); }
    public DelegateCommand RefreshCommand { get; }
    public DashboardViewModel(TrackingApiService api) { _api = api; RefreshCommand = new DelegateCommand(async () => await RefreshAsync()); _ = InitializeAsync(); }
    private async Task InitializeAsync()
    {
        await RefreshAsync();
        try { await _api.StartLiveUpdatesAsync(_ => System.Windows.Application.Current.Dispatcher.InvokeAsync(async () => await RefreshAsync()).Task); StatusMessage += " Live updates connected."; }
        catch (Exception ex) { StatusMessage += " Live updates unavailable: " + ex.Message; }
    }
    private async Task RefreshAsync()
    {
        try { var rows = await _api.GetDevicesAsync(); Devices.Clear(); foreach (var row in rows) Devices.Add(row); StatusMessage = $"Loaded {rows.Count} enrolled devices. Coordinates appear only when a device owner shares them."; }
        catch (Exception ex) { StatusMessage = "Could not load devices: " + ex.Message; }
    }
}
