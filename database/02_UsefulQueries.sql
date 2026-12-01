USE ConsentMobileTrackingDB;
GO
-- Enrolled devices and sharing status
SELECT Id, MobileNumber, DeviceName, IsSharing, LastSeenUtc, CreatedUtc FROM dbo.Devices ORDER BY CreatedUtc DESC;
-- Location history for one device (replace the GUID)
SELECT TOP (500) Latitude, Longitude, AccuracyMeters, RecordedAtUtc FROM dbo.Locations WHERE DeviceId = '00000000-0000-0000-0000-000000000000' ORDER BY RecordedAtUtc DESC;
