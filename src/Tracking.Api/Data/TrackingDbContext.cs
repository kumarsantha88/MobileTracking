using Microsoft.EntityFrameworkCore;

namespace Tracking.Api.Data;

public sealed class TrackingDbContext(DbContextOptions<TrackingDbContext> options) : DbContext(options)
{
    public DbSet<TrackedDevice> Devices => Set<TrackedDevice>();
    public DbSet<LocationRecord> Locations => Set<LocationRecord>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TrackedDevice>().HasIndex(x => x.MobileNumber);
        modelBuilder.Entity<TrackedDevice>().HasIndex(x => x.ApiKeyHash).IsUnique();
        modelBuilder.Entity<LocationRecord>().HasIndex(x => new { x.DeviceId, x.RecordedAtUtc });
        modelBuilder.Entity<TrackedDevice>().Property(x => x.MobileNumber).HasMaxLength(24);
        modelBuilder.Entity<TrackedDevice>().Property(x => x.DeviceName).HasMaxLength(100);
        modelBuilder.Entity<TrackedDevice>().Property(x => x.ApiKeyHash).HasMaxLength(64);
        modelBuilder.Entity<LocationRecord>().HasOne<TrackedDevice>().WithMany().HasForeignKey(x => x.DeviceId).OnDelete(DeleteBehavior.Cascade);
    }
}
public sealed class TrackedDevice
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string MobileNumber { get; set; } = "";
    public string DeviceName { get; set; } = "";
    public string ApiKeyHash { get; set; } = "";
    public bool IsSharing { get; set; }
    public DateTimeOffset? LastSeenUtc { get; set; }
    public DateTimeOffset CreatedUtc { get; set; } = DateTimeOffset.UtcNow;
}
public sealed class LocationRecord
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid DeviceId { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public double? AccuracyMeters { get; set; }
    public double? AltitudeMeters { get; set; }
    public double? SpeedMetersPerSecond { get; set; }
    public DateTimeOffset RecordedAtUtc { get; set; }
    public DateTimeOffset ReceivedAtUtc { get; set; } = DateTimeOffset.UtcNow;
}
