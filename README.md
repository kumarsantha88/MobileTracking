# Consent Mobile Tracking — .NET 8 starter

A consent-based location sharing sample with an Android app (.NET MAUI), ASP.NET Core Web API, SQL Server, SignalR hub, and WPF desktop client using Prism MVVM.

## Privacy and safety model
- A phone owner registers their own device and explicitly checks the consent box before starting location sharing.
- The phone sends GPS coordinates only while sharing is active. The owner can stop sharing in the app.
- A mobile number is an identifier/label only. It cannot be used to derive a live GPS location.
- The desktop client uses an administrator API key to list devices. Protect this key and do not expose it in a public build.
- This starter's mobile polling loop is foreground-only and is not a guaranteed Android background tracking service. Do not represent it as persistent background tracking. For production background sharing, implement an Android foreground service with a persistent notification, Android 13+ notification permission, Android 14+ foreground-service location declaration, battery/Doze handling, and explicit user stop controls.
- Use TLS with a trusted certificate. The sample uses a development admin-key header; replace it with proper user authentication, authorization, key rotation, rate limiting, audit logging, retention/deletion controls, and secure secret storage before deployment.

## Solution projects
- `Tracking.Contracts`: API request/response DTOs.
- `Tracking.Api`: ASP.NET Core minimal API, EF Core SQL Server persistence, device API keys, SignalR hub.
- `Tracking.Desktop`: WPF + Prism dashboard for enrolled devices and latest shared coordinates.
- `Tracking.Mobile`: .NET MAUI Android app for device registration and explicit location sharing.
- `Tracking.Tests`: MSTest coordinate validation tests.

## Prerequisites
- Visual Studio 2022 17.8+ with .NET 8 SDK.
- For Android: Visual Studio MAUI workload and Android SDK/emulator or physical Android device.
- SQL Server 2019+ and SSMS.

## Database setup
1. In SSMS, connect to your SQL Server instance (for example `localhost`, `.SQLEXPRESS`, or `(localdb)\MSSQLLocalDB`).
2. Execute `database/01_CreateDatabase.sql`.
3. Optionally execute `database/02_UsefulQueries.sql` after replacing the sample device GUID.
4. Update `src/Tracking.Api/appsettings.json` connection string to your actual SQL Server instance.

Example Windows-auth connection string:
`Server=localhost;Database=ConsentMobileTrackingDB;Trusted_Connection=True;TrustServerCertificate=True;`

## Run the API
1. Set `Tracking.Api` as startup project.
2. Change `Security:AdminApiKey` in `appsettings.json` to a long random secret.
3. Trust the local HTTPS development certificate: `dotnet dev-certs https --trust`.
4. Run the API. Check `/health`.
5. If the database schema is not created, run the SQL script in SSMS first.

## Run WPF desktop
1. Copy the same admin key into `src/Tracking.Desktop/appsettings.json`.
2. Set `ApiBaseUrl` to the API HTTPS URL shown by Visual Studio launch profile.
3. Set `Tracking.Desktop` as startup project and run on Windows.
4. Click Refresh to load enrolled devices. Coordinates appear only after the owner shares location.

## Run Android app
1. Set `Tracking.Mobile` as startup project and select an Android emulator or device.
2. Enter the API URL reachable from the phone. Android emulator commonly reaches host machine via `https://10.0.2.2:<port>/`; physical phone needs the development PC's LAN address and a trusted certificate.
3. Enter the owner's mobile number and device name; tap Register this device.
4. Read the consent statement, check the consent box, and tap Start location sharing.
5. Tap Stop sharing to stop updates. Close/restart behavior is not background-service guaranteed in this starter.

## Build and tests
```bash
dotnet restore ConsentMobileTracking.sln
dotnet test tests/Tracking.Tests/Tracking.Tests.csproj
```
Build API and WPF on Windows with .NET 8. Build Android after installing the MAUI Android workload:
```bash
dotnet workload install maui-android
dotnet build src/Tracking.Mobile/Tracking.Mobile.csproj -f net8.0-android
```

## API endpoints
- `GET /health`
- `POST /api/devices/register` — JSON `{ "mobileNumber": "+911234567890", "deviceName": "My Android" }`; returns one-time API key. Store it securely.
- `POST /api/location` — requires `X-Device-Key`; sends a location only with `sharingConsent: true`.
- `POST /api/devices/stop-sharing` — requires `X-Device-Key`.
- `GET /api/devices` — requires `X-Admin-Key`.
- `GET /api/devices/{id}/history?from=...&to=...` — requires `X-Admin-Key`.
- SignalR hub: `/hubs/location`, event `LocationUpdated`.

## Current limitations / production TODO
- The desktop dashboard subscribes to SignalR location events and refreshes the device list. Map rendering is not included; integrate a licensed map provider for map display.
- Android sample polls while the app remains active; implement a compliant foreground service before relying on background updates.
- Device registration is open in the sample. Production must bind registration to a verified account/OTP and prevent unauthorized enrollment.
- Admin API key is a starter mechanism, not a substitute for OAuth/OIDC and role-based authorization.
- Add data retention policies, delete/export controls, consent timestamps/version, audit trail, encryption at rest, monitoring, and security testing.
- Map provider/API key and terms are not bundled; integrate a licensed map provider for map display.
