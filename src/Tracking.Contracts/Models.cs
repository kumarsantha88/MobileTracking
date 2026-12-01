namespace Tracking.Contracts;

public sealed record RegisterDeviceRequest(string MobileNumber, string DeviceName);
public sealed record RegisterDeviceResponse(Guid DeviceId, string ApiKey);
public sealed record LocationUpdateRequest(double Latitude, double Longitude, double? AccuracyMeters, double? AltitudeMeters, double? SpeedMetersPerSecond, DateTimeOffset RecordedAtUtc, bool SharingConsent);
public sealed record DeviceDto(Guid Id, string MobileNumber, string DeviceName, bool IsSharing, DateTimeOffset? LastSeenUtc, double? Latitude, double? Longitude);
public sealed record LocationDto(Guid Id, Guid DeviceId, double Latitude, double Longitude, double? AccuracyMeters, DateTimeOffset RecordedAtUtc);
