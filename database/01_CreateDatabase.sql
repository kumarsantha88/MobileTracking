IF DB_ID(N'ConsentMobileTrackingDB') IS NULL CREATE DATABASE ConsentMobileTrackingDB;
GO
USE ConsentMobileTrackingDB;
GO
IF OBJECT_ID('dbo.Devices','U') IS NULL
CREATE TABLE dbo.Devices(
 Id uniqueidentifier NOT NULL CONSTRAINT PK_Devices PRIMARY KEY,
 MobileNumber nvarchar(24) NOT NULL,
 DeviceName nvarchar(100) NOT NULL,
 ApiKeyHash char(64) NOT NULL,
 IsSharing bit NOT NULL CONSTRAINT DF_Devices_IsSharing DEFAULT(0),
 LastSeenUtc datetimeoffset NULL,
 CreatedUtc datetimeoffset NOT NULL CONSTRAINT DF_Devices_CreatedUtc DEFAULT(SYSUTCDATETIME()),
 CONSTRAINT UQ_Devices_ApiKeyHash UNIQUE(ApiKeyHash));
GO
IF OBJECT_ID('dbo.Locations','U') IS NULL
CREATE TABLE dbo.Locations(
 Id uniqueidentifier NOT NULL CONSTRAINT PK_Locations PRIMARY KEY,
 DeviceId uniqueidentifier NOT NULL,
 Latitude float NOT NULL,
 Longitude float NOT NULL,
 AccuracyMeters float NULL,
 AltitudeMeters float NULL,
 SpeedMetersPerSecond float NULL,
 RecordedAtUtc datetimeoffset NOT NULL,
 ReceivedAtUtc datetimeoffset NOT NULL CONSTRAINT DF_Locations_ReceivedUtc DEFAULT(SYSUTCDATETIME()),
 CONSTRAINT FK_Locations_Devices FOREIGN KEY(DeviceId) REFERENCES dbo.Devices(Id) ON DELETE CASCADE,
 CONSTRAINT CK_Locations_Latitude CHECK(Latitude BETWEEN -90 AND 90),
 CONSTRAINT CK_Locations_Longitude CHECK(Longitude BETWEEN -180 AND 180));
GO
CREATE INDEX IX_Devices_MobileNumber ON dbo.Devices(MobileNumber);
CREATE INDEX IX_Locations_DeviceId_RecordedAtUtc ON dbo.Locations(DeviceId,RecordedAtUtc DESC);
GO
