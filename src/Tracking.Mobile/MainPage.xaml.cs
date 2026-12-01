using System.Net.Http.Json;
using Tracking.Contracts;
namespace Tracking.Mobile;
public partial class MainPage : ContentPage
{
    private string? _apiKey; private Guid _deviceId; private readonly LocationShareService _share;
    public MainPage(LocationShareService share) { InitializeComponent(); _share = share; ApiUrlEntry.Text = Preferences.Get("apiUrl", "https://10.0.2.2:7041/"); _apiKey = Preferences.Get("deviceKey", null); if (!string.IsNullOrWhiteSpace(_apiKey)) KeyLabel.Text = "This device is registered. API key is stored locally."; }
    private async void OnRegisterClicked(object sender, EventArgs e)
    {
        try { var baseUrl = ApiUrlEntry.Text?.Trim(); if (string.IsNullOrWhiteSpace(baseUrl) || !Uri.TryCreate(baseUrl, UriKind.Absolute, out _)) throw new InvalidOperationException("Enter a valid API URL.");
            var http = new HttpClient { BaseAddress = new Uri(baseUrl) }; var response = await http.PostAsJsonAsync("api/devices/register", new RegisterDeviceRequest(MobileEntry.Text ?? "", DeviceEntry.Text ?? "")); response.EnsureSuccessStatusCode(); var result = await response.Content.ReadFromJsonAsync<RegisterDeviceResponse>(); if (result is null) throw new Exception("Registration response was empty."); _deviceId = result.DeviceId; _apiKey = result.ApiKey; Preferences.Set("deviceKey", _apiKey); Preferences.Set("deviceId", _deviceId.ToString()); Preferences.Set("apiUrl", baseUrl); KeyLabel.Text = "Device registered. Keep this phone's API key private."; StatusLabel.Text = "Registered; not sharing.";
        } catch (Exception ex) { await DisplayAlert("Registration failed", ex.Message, "OK"); }
    }
    private async void OnStartClicked(object sender, EventArgs e)
    {
        if (!ConsentCheck.IsChecked) { await DisplayAlert("Consent required", "Please confirm that you consent to sharing this phone's GPS location.", "OK"); return; }
        if (string.IsNullOrWhiteSpace(_apiKey)) { await DisplayAlert("Register first", "Register this device before sharing.", "OK"); return; }
        try { var status = await _share.StartAsync(ApiUrlEntry.Text!, _apiKey); StatusLabel.Text = status; } catch (Exception ex) { await DisplayAlert("Cannot start sharing", ex.Message, "OK"); }
    }
    private async void OnStopClicked(object sender, EventArgs e) { await _share.StopAsync(); StatusLabel.Text = "Sharing stopped."; }
}
